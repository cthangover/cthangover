/* ============================================================
   cthangover — technical articles.
   Content: articles/articles-index.json (build-articles-index.py from
   articles/<slug>/index[.<lang>].md, refs.json, topics.json).
   Routes: #/articles (list), #/articles/topic/<path> (list of a topic
   subtree), #/articles/<slug>[#<heading id>] (article); ?lang=<lang>,
   ?tags=a,b (list filter). Old /articles/<slug> paths are redirected
   here by main.js (nginx) or 404.html (GitHub Pages).
   ============================================================ */
(function () {
  "use strict";

  var INDEX_URL = "/articles/articles-index.json";
  var MEDIA_BASE = "/articles/";
  var GIT_BASE = "https://git.cthangover.ru/cthangover/cthangover/src/branch/master/site/articles/";
  var MOD_REPO = "https://git.cthangover.ru/cthangover/mod_";
  var CATALOG_URL = "https://git.cthangover.ru/cthangover";
  var CANONICAL_BASE = "https://cthangover.ru/";

  var container = document.getElementById("art-content");
  if (!container) return;

  var treeEl = document.getElementById("artTree");
  var cloudEl = document.getElementById("artCloud");
  var tocEl = document.getElementById("tocBody");
  var searchInput = document.getElementById("artSearch");
  var searchClear = document.getElementById("artSearchClear");
  var crumbsEl = document.getElementById("crumbs");
  var gitEl = document.getElementById("gitLink");
  var sideEl = document.getElementById("artSide");
  var sideToggle = document.getElementById("sideToggle");
  var backEl = document.getElementById("artBack");
  var fallbackEl = document.getElementById("artFallback");
  var pagerEl = document.getElementById("artPager");
  var pagerPrev = document.getElementById("pagerPrev");
  var pagerNext = document.getElementById("pagerNext");
  var pagerPrevT = document.getElementById("pagerPrevT");
  var pagerNextT = document.getElementById("pagerNextT");
  var canonicalLink = document.querySelector('link[rel="canonical"]');

  var index = null;          /* articles-index.json; null until loaded */
  var bySlug = {};
  var topicByPath = {};
  var flat = [];             /* article slugs in tree order — for prev/next */
  var filter = { q: "", tags: [] };   /* shared by the tree and the list */
  var collapsed = {};        /* topic path -> true when folded */
  var route = { view: "list", topic: "", slug: "", frag: "" };
  var shownKey = "";         /* view + slug/topic + lang of what is on screen */
  var cite = null;           /* citation state of the article being parsed */
  var renderSlug = "";       /* slug whose markdown is being parsed (media paths) */
  var renderFiles = {};      /* file= copies of that article: name -> {bytes, lines} */
  var searchTimer = null;

  /* ---------------- data helpers ---------------- */
  /* the site language when the article has it, else the article's primary language */
  function contentLang(a) { return a.langs[lang] ? lang : (a.primary || "en"); }
  function texts(a) { return a.langs[contentLang(a)]; }

  function topicTitle(path) {
    var node = topicByPath[path];
    if (!node) return path.split("/").pop();
    return node.titles[lang] || node.titles.en || path;
  }

  function topicChain(path) {
    var out = [];
    var parts = (path || "").split("/").filter(Boolean);
    for (var i = 1; i <= parts.length; i++) out.push(parts.slice(0, i).join("/"));
    return out;
  }

  function underTopic(path, topic) {
    return !topic || path === topic || path.indexOf(topic + "/") === 0;
  }

  function matchText(text, query) {
    var lower = text.toLowerCase();
    var words = query.toLowerCase().split(/\s+/);
    for (var i = 0; i < words.length; i++) {
      if (words[i] && lower.indexOf(words[i]) === -1) return false;
    }
    return true;
  }

  function matches(a) {
    for (var i = 0; i < filter.tags.length; i++) {
      if (a.tags.indexOf(filter.tags[i]) === -1) return false;
    }
    if (!filter.q) return true;
    var L = texts(a);
    return matchText(L.title + "\n" + L.summary + "\n" + L.markdown + "\n" + a.tags.join(" "), filter.q);
  }

  function filterActive() { return !!(filter.q || filter.tags.length); }

  function countMatches(node) {
    var n = 0;
    for (var i = 0; i < node.articles.length; i++) if (matches(bySlug[node.articles[i]])) n++;
    for (var j = 0; j < node.children.length; j++) n += countMatches(node.children[j]);
    return n;
  }

  function attr(s) { return esc(s).replace(/"/g, "&quot;"); }

  function isRelative(u) {
    return !!u && !/^([a-z][a-z0-9+.-]*:|\/\/|\/|#)/i.test(u);
  }

  function mediaUrl(u) {
    return isRelative(u) ? MEDIA_BASE + renderSlug + "/" + u.replace(/^\.\//, "") : u;
  }

  /* src/poster of raw HTML in markdown (<img>, <video>, <source>) -> article folder */
  function rewriteHtml(s) {
    s = s.replace(/(\b(?:src|poster)\s*=\s*)(["'])([^"']+)\2/gi, function (m, pre, q, u) {
      return pre + q + mediaUrl(u) + q;
    });
    return s.replace(/<img\b(?![^>]*\bloading\s*=)/gi, '<img loading="lazy"');
  }

  /* ---------------- routes ---------------- */
  function parseRoute() {
    var h = location.hash || "";
    var m;
    if (h.indexOf("#/") === 0) {
      var body = h.slice(2), frag = "";
      var fi = body.indexOf("#");
      if (fi !== -1) { frag = body.slice(fi + 1); body = body.slice(0, fi); }
      body = body.replace(/\/+$/, "");
      if (body === "" || body === "articles") return { view: "list", topic: "", slug: "", frag: frag };
      if ((m = body.match(/^articles\/topic\/(.+)$/))) return { view: "list", topic: m[1], slug: "", frag: frag };
      return { view: "article", topic: "", slug: body.replace(/^articles\//, ""), frag: frag };
    }
    if (h.length > 1) {
      /* a plain in-page anchor (#h-3, #ref-x): stay on the current route */
      return { view: route.view, topic: route.topic, slug: route.slug, frag: h.slice(1) };
    }
    var pm = location.pathname.match(/^\/articles\/([^\/]+)\/?$/i);
    if (pm) return { view: "article", topic: "", slug: pm[1], frag: "" };
    return { view: "list", topic: "", slug: "", frag: "" };
  }

  function routeHash(r) {
    if (r.view === "article") return "#/articles/" + r.slug;
    return "#/articles" + (r.topic ? "/topic/" + r.topic : "");
  }

  function writeRoute(frag) {
    var url = new URL(location.href);
    url.searchParams.set("lang", lang);
    if (route.view === "list" && filter.tags.length) url.searchParams.set("tags", filter.tags.join(","));
    else url.searchParams.delete("tags");
    url.hash = routeHash(route) + (frag ? "#" + frag : "");
    if (url.href !== location.href) history.replaceState(null, "", url.href);
  }

  /* ---------------- sidebar: tag cloud ---------------- */
  function renderCloud() {
    var html = "";
    for (var i = 0; i < index.tags.length; i++) {
      var tg = index.tags[i];
      var on = filter.tags.indexOf(tg.tag) !== -1;
      html += '<button type="button" class="art-chip' + (on ? " on" : "") + '" data-tag="' + attr(tg.tag) +
              '" aria-pressed="' + on + '">#' + esc(tg.tag) + ' <span class="n">' + tg.count + "</span></button>";
    }
    if (filter.tags.length) {
      html += '<button type="button" class="art-chip art-reset" data-reset="tags">× ' + esc(t("art_reset")) + "</button>";
    }
    cloudEl.innerHTML = html;
  }

  /* ---------------- sidebar: topic tree ---------------- */
  function renderTree() {
    var active = filterActive();
    var html = "";
    (function walk(nodes, depth) {
      for (var i = 0; i < nodes.length; i++) {
        var node = nodes[i];
        var cnt = countMatches(node);
        if (active && !cnt) continue;
        var open = !collapsed[node.path];
        var cur = route.view === "list" && route.topic === node.path;
        html += '<div class="art-grp' + (cur ? " on" : "") + '" style="--d:' + depth + '">' +
                '<button type="button" class="art-caret" data-path="' + attr(node.path) + '" aria-expanded="' + open +
                '" aria-label="' + attr(topicTitle(node.path)) + '">▾</button>' +
                '<a href="#/articles/topic/' + attr(node.path) + '">' + esc(topicTitle(node.path)) + "</a>" +
                '<span class="art-cnt">' + cnt + "</span></div>";
        if (!open) continue;
        for (var j = 0; j < node.articles.length; j++) {
          var a = bySlug[node.articles[j]];
          if (active && !matches(a)) continue;
          var on = route.view === "article" && route.slug === a.slug;
          html += '<a href="#/articles/' + a.slug + '" class="art-link' + (on ? " on" : "") + '" style="--d:' + (depth + 1) + '">' +
                  '<span class="t">' + esc(texts(a).title) + '</span><span class="dt">' + esc(a.date) + "</span></a>";
        }
        walk(node.children, depth + 1);
      }
    })(index.topics, 0);
    treeEl.innerHTML = html || '<div class="empty">∅</div>';
  }

  /* ---------------- shared pieces ---------------- */
  function tagChips(tags) {
    var html = "";
    for (var i = 0; i < tags.length; i++) {
      var on = filter.tags.indexOf(tags[i]) !== -1;
      html += '<button type="button" class="art-chip sm' + (on ? " on" : "") + '" data-tag="' + attr(tags[i]) + '">#' + esc(tags[i]) + "</button>";
    }
    return html;
  }

  function modsHtml(mods) {
    var out = [];
    for (var i = 0; i < mods.length; i++) {
      var m = mods[i];
      if (m.public) {
        out.push('<a class="art-mod" href="' + MOD_REPO + attr(m.id) + '" target="_blank" rel="noopener"><code>' + esc(m.id) + "</code></a>");
      } else {
        out.push('<span class="art-mod priv"><code>' + esc(m.id) + '</code><span class="art-badge">' + esc(t("art_private")) + "</span></span>");
      }
    }
    return out.join(" ");
  }

  function topicCrumbsHtml(path, linked) {
    var chain = topicChain(path), out = [];
    for (var i = 0; i < chain.length; i++) {
      out.push(linked ? '<a href="#/articles/topic/' + attr(chain[i]) + '">' + esc(topicTitle(chain[i])) + "</a>"
                      : esc(topicTitle(chain[i])));
    }
    return out.join('<span class="sep"> / </span>');
  }

  function langCodes(a) {
    var out = [];
    for (var i = 0; i < LANGS.length; i++) if (a.langs[LANGS[i][0]]) out.push(LANGS[i][0]);
    return out;
  }

  /* ---------------- list view ---------------- */
  function renderList() {
    var known = !route.topic || topicByPath[route.topic];
    var groups = [], total = 0;
    (function walk(nodes) {
      for (var i = 0; i < nodes.length; i++) {
        var n = nodes[i];
        if (underTopic(n.path, route.topic)) {
          var slugs = [];
          for (var j = 0; j < n.articles.length; j++) if (matches(bySlug[n.articles[j]])) slugs.push(n.articles[j]);
          if (slugs.length) { groups.push({ path: n.path, slugs: slugs }); total += slugs.length; }
        }
        walk(n.children);
      }
    })(known ? index.topics : []);

    var html = '<header class="art-listhead"><h1>' + esc(t("art_title")) + "</h1>" +
               '<p class="art-lead">' + esc(t("art_intro")) + "</p>";
    if (route.topic) {
      html += '<p class="art-topicline"><span class="art-crumbs">' + topicCrumbsHtml(route.topic, true) + "</span>" +
              ' <a href="#/articles" class="art-x">× ' + esc(t("art_all")) + "</a></p>";
    }
    if (filterActive()) html += '<p class="art-found">' + esc(t("art_found", { n: total })) + "</p>";
    html += "</header>";

    if (!known) {
      html += '<div class="docs-error">' + esc(t("not_found")) + ": <code>" + esc(route.topic) + "</code></div>";
    } else if (!total) {
      html += '<div class="art-empty">' + esc(t("art_empty")) + ' <a href="#/articles" data-reset="all">' + esc(t("art_reset")) + "</a></div>";
    }
    for (var g = 0; g < groups.length; g++) {
      html += '<section class="art-group"><h2 class="art-gh">' + topicCrumbsHtml(groups[g].path, false) + "</h2>";
      for (var k = 0; k < groups[g].slugs.length; k++) html += cardHtml(bySlug[groups[g].slugs[k]]);
      html += "</section>";
    }
    container.lang = lang;
    container.innerHTML = html;
    buildToc(CTRender.addHeadingIds(container), true);

    fallbackEl.hidden = true;
    pagerEl.hidden = true;
    backEl.hidden = !route.topic;
    crumbsEl.innerHTML = "articles" + (route.topic ? topicChain(route.topic).map(function (p) {
      return " / <b>" + esc(p.split("/").pop()) + "</b>";
    }).join("") : "");
    if (gitEl) gitEl.href = GIT_BASE.replace(/\/$/, "");
    document.title = (route.topic && known ? topicTitle(route.topic) + " — " : "") + t("art_title") + " — cthangover";
    if (canonicalLink) canonicalLink.setAttribute("href", CANONICAL_BASE + "articles.html");
  }

  function cardHtml(a) {
    var L = texts(a);
    var codes = langCodes(a);
    var cover = a.cover
      ? '<a class="art-cover" href="#/articles/' + a.slug + '" tabindex="-1"><img src="' + attr(MEDIA_BASE + a.slug + "/" + a.cover) +
        '" alt="' + attr(a.cover_alt || "") + '" loading="lazy" decoding="async"></a><div class="art-cbody">'
      : "";
    return '<article class="art-card' + (a.cover ? " has-cover" : "") + '">' + cover +
      '<div class="art-cmeta"><span class="art-date">' + esc(a.date) + "</span>" +
      (codes.length > 1 ? '<span class="art-clangs">' + esc(codes.join(" · ").toUpperCase()) + "</span>" : "") + "</div>" +
      '<h3 class="art-ctitle"><a href="#/articles/' + a.slug + '">' + esc(L.title) + "</a></h3>" +
      '<p class="art-csum">' + esc(L.summary) + "</p>" +
      '<div class="art-tags">' + tagChips(a.tags) + "</div>" +
      (a.mods.length ? '<div class="art-cmods">' + modsHtml(a.mods) + "</div>" : "") +
      (a.cover ? "</div>" : "") + "</article>";
  }

  /* ---------------- article view ---------------- */
  function sourceFile(cl) { return cl === "en" ? "index.md" : "index." + cl + ".md"; }

  function renderArticle() {
    var a = bySlug[route.slug];
    if (!a) {
      container.lang = lang;
      container.innerHTML = '<div class="docs-error">' + esc(t("not_found")) + ": <code>" + esc(route.slug) + "</code></div>";
      tocEl.innerHTML = '<span class="none">—</span>';
      fallbackEl.hidden = true; pagerEl.hidden = true; backEl.hidden = false;
      document.title = t("art_title") + " — cthangover";
      return;
    }
    var cl = contentLang(a), L = a.langs[cl];
    var refs = {};
    for (var i = 0; i < a.refs.length; i++) refs[a.refs[i].id] = a.refs[i];

    cite = { order: [], num: {}, refs: refs };
    renderSlug = a.slug;
    renderFiles = a.files || {};
    var body;
    try { body = marked.parse(L.markdown); } finally { renderSlug = ""; renderFiles = {}; }
    var order = cite.order;
    cite = null;

    container.lang = cl;
    container.innerHTML = headerHtml(a, cl, L) + '<div class="art-body">' + body + "</div>" +
      (a.mods.length ? '<div class="art-codeblock"><span class="lbl">' + esc(t("art_code")) + "</span>" + modsHtml(a.mods) + "</div>" : "") +
      refsHtml(order, refs) + stampHtml();
    var heads = CTRender.addHeadingIds(container);
    CTRender.renderMermaid();
    buildToc(heads, false);

    fallbackEl.hidden = cl === lang;
    if (cl !== lang) {
      /* "available in English" only when the fallback is English; otherwise list the languages */
      fallbackEl.textContent = cl === "en" ? t("not_translated") : t("art_avail", {
        langs: langCodes(a).map(function (code) {
          for (var i = 0; i < LANGS.length; i++) if (LANGS[i][0] === code) return LANGS[i][1];
          return code;
        }).join(", ")
      });
    }
    backEl.hidden = false;
    crumbsEl.innerHTML = "articles" + a.topic.split("/").map(function (s) { return " / <b>" + esc(s) + "</b>"; }).join("") +
                         " / <b>" + esc(a.slug) + "</b>";
    if (gitEl) gitEl.href = GIT_BASE + a.slug + "/" + sourceFile(cl);

    var idx = flat.indexOf(a.slug);
    pagerEl.hidden = false;
    setPager(pagerPrev, pagerPrevT, idx > 0 ? flat[idx - 1] : null);
    setPager(pagerNext, pagerNextT, idx >= 0 && idx < flat.length - 1 ? flat[idx + 1] : null);

    document.title = L.title + " — cthangover";
    if (canonicalLink) canonicalLink.setAttribute("href", CANONICAL_BASE + "articles/" + a.slug);
  }

  function setPager(el, titleEl, slug) {
    el.classList.toggle("invisible", !slug);
    if (!slug) return;
    el.setAttribute("href", "#/articles/" + slug);
    titleEl.textContent = texts(bySlug[slug]).title;
  }

  function headerHtml(a, cl, L) {
    var codes = langCodes(a), pills = "";
    if (codes.length > 1) {
      for (var i = 0; i < codes.length; i++) {
        pills += '<button type="button" class="' + (codes[i] === cl ? "sel" : "") + '" data-l="' + codes[i] +
                 '" aria-pressed="' + (codes[i] === cl) + '">' + codes[i].toUpperCase() + "</button>";
      }
      pills = '<div class="art-langs" role="group" aria-label="' + attr(t("art_lang")) + '"><span class="lbl">' +
              esc(t("art_lang")) + "</span>" + pills + "</div>";
    }
    return '<header class="art-head">' +
      '<nav class="art-crumbs">' + topicCrumbsHtml(a.topic, true) + "</nav>" +
      '<div class="art-hmeta"><span class="art-date">' + esc(a.date) + '</span><span class="art-tags">' + tagChips(a.tags) + "</span></div>" +
      "<h1>" + esc(L.title) + "</h1>" +
      '<p class="art-lead">' + esc(L.summary) + "</p>" + pills +
      "</header>";
  }

  function refsHtml(order, refs) {
    if (!order.length) return "";
    var html = '<section class="art-refs"><h2>' + esc(t("art_refs")) + "</h2><ol>";
    for (var i = 0; i < order.length; i++) {
      var r = refs[order[i]];
      var head = [];
      if (r.authors) head.push(esc(r.authors));
      head.push('<a href="' + attr(r.url) + '" target="_blank" rel="noopener">' + esc(r.title) + "</a>");
      var pub = [r.publisher, r.year].filter(Boolean).join(", ");
      if (pub) head.push(esc(pub));
      if (r.fetched) head.push(esc(t("art_accessed")) + " " + esc(r.fetched));
      html += '<li id="ref-' + attr(r.id) + '"><div class="art-ref">' + head.join(". ") + ".</div>";
      for (var k = 0; k < r.passages.length; k++) {
        var p = r.passages[k];
        html += '<blockquote class="art-pass ' + attr(p.kind) + '"><span class="k">' +
                esc(t(p.kind === "agreement" ? "art_agreement" : "art_quote")) + "</span>" + esc(p.text) + "</blockquote>";
      }
      html += "</li>";
    }
    return html + "</ol></section>";
  }

  function stampHtml() {
    var parts = t("art_stamp").split("{catalog}");
    var link = '<a href="' + CATALOG_URL + '" target="_blank" rel="noopener">git.cthangover.ru</a>';
    return '<aside class="art-stamp"><span class="art-seal" aria-hidden="true">✓</span><p>' +
           esc(parts[0]) + (parts.length > 1 ? link + esc(parts.slice(1).join("")) : "") + "</p></aside>";
  }

  /* ---------------- TOC + scrollspy (docs approach) ---------------- */
  function buildToc(heads, onlyH2) {
    var out = "", n = 0;
    for (var i = 0; i < heads.length; i++) {
      var tag = heads[i].tagName;
      if (tag === "H1" || (onlyH2 && tag !== "H2")) continue;
      var cls = tag === "H3" || tag === "H4" ? "l3" : "";
      out += '<a href="' + routeHash(route) + "#" + heads[i].id + '" class="' + cls + '" data-i="' + i + '">' + esc(heads[i].textContent) + "</a>";
      n++;
    }
    tocEl.innerHTML = out || '<span class="none">—</span>';
    if (!n) { window.onscroll = null; return; }
    var links = tocEl.querySelectorAll("a");
    for (var j = 0; j < links.length; j++) {
      (function (a, k) {
        a.addEventListener("click", function (e) {
          e.preventDefault();
          scrollToId(heads[k].id);
        });
      })(links[j], +links[j].getAttribute("data-i"));
    }
    window.onscroll = function () {
      var cur = -1;
      for (var q = 0; q < heads.length; q++) {
        if (heads[q].getBoundingClientRect().top < 130) cur = q;
      }
      for (var w = 0; w < links.length; w++) {
        links[w].classList.toggle("spy", +links[w].getAttribute("data-i") === cur);
      }
    };
  }

  function scrollToId(id) {
    var target = document.getElementById(id);
    if (!target || !container.contains(target)) return false;
    writeRoute(id);
    target.scrollIntoView({ behavior: "smooth", block: "start" });
    if (/^ref-/.test(id)) {
      target.classList.remove("flash");
      void target.offsetWidth;
      target.classList.add("flash");
    }
    return true;
  }

  /* ---------------- render ---------------- */
  function render() {
    if (!index) return;
    route = parseRoute();
    renderCloud();
    renderTree();
    if (route.view === "article") renderArticle(); else renderList();
    writeRoute(route.frag);
    var key = route.view + ":" + (route.slug || route.topic) + ":" + lang;
    if (key !== shownKey) {
      shownKey = key;
      setSideOpen(false);
      window.scrollTo(0, 0);
    }
    if (route.frag) {
      var target = document.getElementById(route.frag);
      if (target && container.contains(target)) target.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  }

  /* filter changed: tree, cloud and (on the list view) cards */
  function refresh() {
    renderCloud();
    renderTree();
    if (route.view === "list") renderList();
    writeRoute("");
  }

  function toggleTag(tag) {
    var i = filter.tags.indexOf(tag);
    if (i === -1) filter.tags.push(tag); else filter.tags.splice(i, 1);
  }

  function clearSearch() {
    filter.q = "";
    if (searchInput) searchInput.value = "";
    if (searchClear) searchClear.classList.remove("visible");
  }

  /* chips and reset links: in the content they lead to the list, in the cloud they filter in place */
  function onFilterClick(e) {
    var el = e.target.closest ? e.target.closest("[data-tag],[data-reset]") : null;
    if (!el) return false;
    e.preventDefault();
    var reset = el.getAttribute("data-reset");
    if (reset === "all") { filter.tags = []; clearSearch(); }
    else if (reset) filter.tags = [];
    else toggleTag(el.getAttribute("data-tag"));
    var toList = container.contains(el) && (route.view !== "list" || (reset === "all" && route.topic));
    if (toList) location.hash = "#/articles";
    else refresh();
    return true;
  }

  /* ---------------- code blocks: src= caption, file= whole file ---------------- */
  /* repo path -> public mod file link, private mod chip, or a plain path */
  function srcHtml(src) {
    var m = src.match(/^mods\/([^\/]+)\/(.+)$/);
    if (m) {
      return '<a class="art-mod" href="' + MOD_REPO + attr(m[1]) + "/src/branch/master/" + attr(m[2]) +
             '" target="_blank" rel="noopener"><code>' + esc(src) + "</code></a>";
    }
    if (/^mods_private\//.test(src)) {
      return '<span class="art-mod priv"><code>' + esc(src) + '</code><span class="art-badge">' + esc(t("art_private")) + "</span></span>";
    }
    return "<code>" + esc(src) + "</code>";
  }

  function sizeText(bytes) {
    return bytes < 1024 ? bytes + " B" : (bytes / 1024).toFixed(1) + " KB";
  }

  function codeBlockHtml(token) {
    var info = CTRender.parseInfo(token.lang);
    var src = info.attrs.src, file = info.attrs.file;
    if (!src && !file) return false;
    var cap = '<div class="art-code-cap">' + (src ? srcHtml(src) : "<code>" + esc(file) + "</code>");
    if (!file) return '<div class="art-code">' + cap + "</div>" + CTRender.highlightBlock(info.lang, token.text || "") + "</div>\n";
    var meta = renderFiles[file] || {};
    var url = MEDIA_BASE + renderSlug + "/" + file;
    cap += '<span class="art-code-meta">' + esc(t("art_lines", { n: meta.lines || "?" })) + " · " + esc(sizeText(meta.bytes || 0)) + "</span>" +
           '<span class="art-code-act"><button type="button" class="art-code-toggle" data-url="' + attr(url) + '" data-lang="' + attr(info.lang) +
           '" aria-expanded="false">' + esc(t("art_show_file")) + "</button>" +
           '<a href="' + attr(url) + '" download="' + attr(file) + '">' + esc(t("art_download")) + "</a></span>";
    return '<div class="art-code art-file">' + cap + '</div><div class="art-code-body" hidden></div></div>\n';
  }

  function loadText(url, onOk, onFail) {
    var xhr = new XMLHttpRequest();
    xhr.open("GET", url, true);
    xhr.onload = function () { if (xhr.status === 200 || xhr.status === 0) onOk(xhr.responseText); else onFail(); };
    xhr.onerror = onFail;
    xhr.send();
  }

  /* first expand loads and highlights the file, then shows it in one step */
  function toggleFile(btn) {
    var box = btn.closest(".art-code");
    var body = box.querySelector(".art-code-body");
    function show(open) {
      body.hidden = !open;
      box.classList.toggle("open", open);
      btn.setAttribute("aria-expanded", open ? "true" : "false");
      btn.textContent = t(open ? "art_hide_file" : "art_show_file");
    }
    if (body.hasChildNodes()) { show(body.hidden); return; }
    btn.disabled = true;
    loadText(btn.getAttribute("data-url"), function (text) {
      btn.disabled = false;
      body.innerHTML = CTRender.highlightBlock(btn.getAttribute("data-lang"), text);
      show(true);
    }, function () {
      btn.disabled = false;
    });
  }

  function onContentClick(e) {
    if (onFilterClick(e)) return;
    var codeBtn = e.target.closest("button.art-code-toggle");
    if (codeBtn) { toggleFile(codeBtn); return; }
    var pill = e.target.closest("button[data-l]");
    if (pill) { setLang(pill.getAttribute("data-l")); return; }
    var a = e.target.closest("a[href]");
    if (!a) return;
    var href = a.getAttribute("href");
    if (href.charAt(0) === "#" && href.indexOf("#/") !== 0) {
      if (scrollToId(href.slice(1))) e.preventDefault();
    }
  }

  /* ---------------- sidebar on phones / search ---------------- */
  function setSideOpen(open) {
    if (!sideEl || !sideToggle) return;
    sideEl.classList.toggle("open", open);
    sideToggle.setAttribute("aria-expanded", open ? "true" : "false");
  }

  function bindSidebar() {
    if (sideToggle) {
      sideToggle.addEventListener("click", function () { setSideOpen(!sideEl.classList.contains("open")); });
    }
    cloudEl.addEventListener("click", onFilterClick);
    treeEl.addEventListener("click", function (e) {
      var btn = e.target.closest("button.art-caret");
      if (!btn) return;
      var path = btn.getAttribute("data-path");
      collapsed[path] = !collapsed[path];
      renderTree();
    });
    searchInput.addEventListener("input", function () {
      searchClear.classList.toggle("visible", searchInput.value.length > 0);
      clearTimeout(searchTimer);
      searchTimer = setTimeout(function () {
        filter.q = searchInput.value.trim();
        refresh();
      }, 180);
    });
    searchClear.addEventListener("click", function () {
      clearSearch();
      refresh();
      searchInput.focus();
    });
    document.addEventListener("keydown", function (e) {
      if (e.key === "/" && document.activeElement !== searchInput && !/^(INPUT|TEXTAREA)$/.test(document.activeElement.tagName)) {
        e.preventDefault();
        setSideOpen(true);
        searchInput.focus();
      }
    });
  }

  /* ---------------- markdown ---------------- */
  function configureMarkdown() {
    CTRender.configureMarked({
      base: function () { return "articles/" + (renderSlug || "_") + "/index"; },
      href: function (page, isDir, siteDocs) {
        if (siteDocs) return "/docs.html#/docs/" + page;
        var d = page.match(/^docs\/(.+)$/);
        if (d) return "/docs.html#/docs/" + d[1];
        var m = page.match(/^articles\/([a-z0-9-]+)(?:\/(.+))?$/);
        if (!m) return null;
        if (!m[2] || /^index(\.[a-z]{2})?$/.test(m[2])) return "#/articles/" + m[1];
        return MEDIA_BASE + m[1] + "/" + m[2]; /* another file of an article folder */
      },
    });
    marked.use({
      walkTokens: function (token) {
        if (!renderSlug) return;
        if (token.type === "link" && token.href) {
          var m = token.href.match(/^\/articles\/([a-z0-9-]+)\/?(#.*)?$/);
          if (m) token.href = "#/articles/" + m[1] + (m[2] || "");
        } else if (token.type === "image" && token.href) {
          token.href = mediaUrl(token.href);
        } else if (token.type === "html" && token.text) {
          token.text = rewriteHtml(token.text);
        }
      },
      extensions: [{
        /* [@ref-id] -> numbered link to the References section; code spans never reach here */
        name: "cite",
        level: "inline",
        start: function (src) { var i = src.indexOf("[@"); return i < 0 ? undefined : i; },
        tokenizer: function (src) {
          var m = /^\[@([a-z0-9-]+)\]/.exec(src);
          if (m) return { type: "cite", raw: m[0], id: m[1] };
        },
        renderer: function (token) {
          if (!cite) return esc(token.raw);
          if (!cite.refs[token.id]) return '<sup class="art-cite bad">[?' + esc(token.id) + "]</sup>";
          if (!cite.num[token.id]) { cite.order.push(token.id); cite.num[token.id] = cite.order.length; }
          return '<sup class="art-cite"><a href="#ref-' + token.id + '" data-ref="' + token.id + '">[' + cite.num[token.id] + "]</a></sup>";
        },
      }],
      renderer: {
        code: function (token) { return renderSlug ? codeBlockHtml(token) : false; },
        /* a lone titled image is a figure, not a paragraph */
        paragraph: function (token) {
          if (renderSlug && token.tokens && token.tokens.length === 1 && token.tokens[0].type === "image" && token.tokens[0].title) {
            return this.parser.parseInline(token.tokens) + "\n";
          }
          return false;
        },
        image: function (token) {
          if (!renderSlug) return false;
          var href = token.href || "", media;
          if (/\.(webm|mp4)(\?.*)?$/i.test(href)) {
            media = '<video src="' + attr(href) + '" controls muted loop playsinline preload="metadata"' +
                    (token.text ? ' aria-label="' + attr(token.text) + '"' : "") + "></video>";
          } else {
            media = '<img src="' + attr(href) + '" alt="' + attr(token.text || "") + '" loading="lazy">';
          }
          if (!token.title) return media;
          return '<figure class="art-fig">' + media + "<figcaption>" + esc(token.title) + "</figcaption></figure>";
        },
      },
    });
  }

  /* ---------------- index ---------------- */
  function useIndex(data) {
    index = data;
    bySlug = {};
    for (var i = 0; i < data.articles.length; i++) bySlug[data.articles[i].slug] = data.articles[i];
    topicByPath = {};
    flat = [];
    (function walk(nodes) {
      for (var j = 0; j < nodes.length; j++) {
        topicByPath[nodes[j].path] = nodes[j];
        for (var k = 0; k < nodes[j].articles.length; k++) flat.push(nodes[j].articles[k]);
        walk(nodes[j].children);
      }
    })(data.topics);
    var known = {};
    for (var n = 0; n < data.tags.length; n++) known[data.tags[n].tag] = true;
    var m = location.search.match(/[?&]tags=([^&#]*)/);
    if (m) {
      filter.tags = decodeURIComponent(m[1]).split(",").filter(function (tg) { return known[tg]; });
    }
  }

  document.addEventListener("DOMContentLoaded", function () {
    initHeaderChrome("articles");
    configureMarkdown();
    bindSidebar();
    container.addEventListener("click", onContentClick);
    window.addEventListener("hashchange", render);
    document.addEventListener("langchange", render);
    window.addEventListener("load", function () {
      if (index && route.view === "article") CTRender.renderMermaid();
    });
    container.innerHTML = '<div class="docs-error">…</div>';
    CTRender.loadJson(INDEX_URL, function (data) {
      useIndex(data);
      render();
    }, function () {
      container.innerHTML = '<div class="docs-error">Failed to load <code>' + esc(INDEX_URL) + "</code></div>";
    });
  });

  /* exposed for tests */
  window.CTArticles = { parseRoute: parseRoute, rewriteHtml: rewriteHtml };
})();

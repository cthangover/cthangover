/* ============================================================
   cthangover — страница документации.
   Контент: docs/docs-index.json (собирается build-docs-index.py
   из docs/** (md). Маршрут: ?lang=<lang>#/docs/<slug>, также ?p=<slug>.
   Поддерживаются старые адреса /docs/<slug> (через редирект
   на главной). Поиск — полнотекстовый по JSON-индексу.
   ============================================================ */
(function () {
  "use strict";

  var INDEX_URL = "/docs/docs-index.json";
  var GIT_BASE = "https://git.cthangover.ru/cthangover/cthangover/src/branch/master/site/docs/";

  var container = document.getElementById("docs-content");
  if (!container) return;

  var treeEl = document.getElementById("docsTree");
  var tocEl = document.getElementById("tocBody");
  var searchInput = document.getElementById("docsSearch");
  var searchClear = document.getElementById("searchClear");
  var crumbsEl = document.getElementById("crumbs");
  var gitEl = document.getElementById("gitLink");
  var sideEl = document.getElementById("docsSide");
  var sideToggle = document.getElementById("sideToggle");
  var fallbackEl = document.getElementById("docsFallback");
  var metaEl = document.getElementById("docMeta");
  var pagerPrev = document.getElementById("pagerPrev");
  var pagerNext = document.getElementById("pagerNext");
  var pagerPrevT = document.getElementById("pagerPrevT");
  var pagerNextT = document.getElementById("pagerNextT");

  var canonicalLink = document.querySelector('link[rel="canonical"]');

  var docsIndex = null;     /* slug -> markdown; null, пока индекс не загружен */
  var docsTree = [];
  var flat = [];            /* [{slug,title}] в порядке дерева — для prev/next */
  var currentPage = null;
  var searchTimer = null;

  /* ---------------- дерево / плоский список ---------------- */
  function buildFlat(nodes) {
    flat = [];
    (function walk(list) {
      for (var i = 0; i < list.length; i++) {
        var n = list[i];
        if (n.slug) flat.push({ slug: n.slug, title: n.title });
        if (n.children) walk(n.children);
      }
    })(nodes);
  }

  function translationOf(slug) {
    var translations = docsIndex["_" + lang];
    return translations && translations[slug];
  }

  function nodeTitle(node) {
    var translation = translationOf(node.slug);
    return translation ? translation.title : node.title;
  }

  function pageMarkdown(slug) {
    var translation = translationOf(slug);
    return translation ? translation.markdown : docsIndex[slug];
  }

  function titleOf(slug) {
    for (var i = 0; i < flat.length; i++) {
      if (flat[i].slug === slug) return nodeTitle(flat[i]);
    }
    var parts = slug.split("/");
    return parts[parts.length - 1];
  }

  function matchText(text, query) {
    var lower = text.toLowerCase();
    var words = query.toLowerCase().split(/\s+/);
    for (var i = 0; i < words.length; i++) {
      if (words[i] && lower.indexOf(words[i]) === -1) return false;
    }
    return true;
  }

  function filterTree(nodes, query) {
    var result = [];
    for (var i = 0; i < nodes.length; i++) {
      var n = nodes[i];
      var self = n.slug ? matchText(pageMarkdown(n.slug) || "", query) : false;
      var kids = n.children ? filterTree(n.children, query) : [];
      if (self || kids.length) {
        var copy = { title: n.title, slug: n.slug };
        if (kids.length) copy.children = kids;
        result.push(copy);
      }
    }
    return result;
  }

  function renderTree(query) {
    if (!treeEl) return;
    var nodes = docsTree;
    if (query) nodes = filterTree(docsTree, query);

    if (!nodes.length) {
      treeEl.innerHTML = '<div class="empty">' + esc(query ? "∅" : "…") + "</div>";
      return;
    }

    /* глубина — отступ ссылки: дочерние страницы раздела (configs/game_config)
       визуально вложены в родителя; группы без index.md сбрасывают отступ */
    var html = "";
    (function walk(list, depth) {
      for (var i = 0; i < list.length; i++) {
        var n = list[i];
        if (!n.slug) {
          html += '<div class="grp">' + esc(n.title) + "</div>";
          if (n.children) walk(n.children, 0);
          continue;
        }
        var cls = (n.slug === currentPage ? "on" : "") + (depth ? " sub" : "");
        html += '<a href="#/docs/' + n.slug + '" class="' + cls.trim() +
                '" style="--d:' + depth + '" data-slug="' + n.slug + '">' + esc(nodeTitle(n)) + "</a>";
        if (n.children) walk(n.children, depth + 1);
      }
    })(nodes, 0);

    treeEl.innerHTML = html;
    var links = treeEl.querySelectorAll("a");
    for (var j = 0; j < links.length; j++) {
      links[j].addEventListener("click", function (e) {
        e.preventDefault();
        loadPage(this.getAttribute("data-slug"));
      });
    }
  }

  function currentFilter() {
    return searchInput ? searchInput.value.trim() : "";
  }

  /* ---------------- маршруты ---------------- */
  function parseRoute() {
    var m;
    if ((m = location.hash.match(/^#\/docs\/(.+)$/))) return m[1];
    if (location.hash && location.hash.length > 1 && location.hash.indexOf("#/") !== 0) {
      var target = document.getElementById(location.hash.slice(1));
      if (currentPage && target && container.contains(target)) return currentPage + location.hash;
      return location.hash.slice(1);
    }
    if ((m = location.search.match(/[?&]p=([^&]+)/))) {
      try { return decodeURIComponent(m[1]); } catch (e) { return m[1]; }
    }
    var pm = location.pathname.match(/^\/docs\/(.+?)\/?$/i);
    if (pm) return pm[1];
    return "index";
  }

  function normalizeSlug(slug) {
    slug = (slug || "index").replace(/^\/+|\/+$/g, "");
    if (slug === "" || slug === "docs") slug = "index";
    slug = slug.replace(/^docs\//, "");
    if (!docsIndex[slug] && docsIndex[slug + "/index"]) slug = slug + "/index";
    return slug;
  }

  function writeRoute(slug, frag) {
    var url = new URL(location.href);
    url.searchParams.set("lang", lang);
    url.searchParams.delete("p");
    url.hash = "#/docs/" + slug + (frag ? "#" + frag : "");
    if (url.href !== location.href) history.replaceState(null, "", url.href);
  }

  /* ---------------- загрузка страницы ---------------- */
  function loadPage(slug) {
    if (!docsIndex) return; /* страницу откроет колбэк загрузки индекса */
    var frag = "";
    var fIdx = slug.indexOf("#");
    if (fIdx !== -1) { frag = slug.slice(fIdx + 1); slug = slug.slice(0, fIdx); }
    slug = normalizeSlug(slug);

    var md = pageMarkdown(slug);
    if (typeof md !== "string") {
      fallbackEl.hidden = true;
      container.innerHTML =
        '<div class="docs-error">' + esc(t("not_found")) + ': <code>' + esc(slug) + "</code></div>";
      return;
    }

    currentPage = slug;
    var contentLang = translationOf(slug) ? lang : "en";
    container.lang = contentLang;
    container.innerHTML = marked.parse(md);
    var heads = CTRender.addHeadingIds(container);
    CTRender.renderMermaid();
    buildToc(heads);
    updateChrome(slug);
    bindInternalLinks();

    writeRoute(slug, frag);
    var title = titleOf(slug);
    document.title = title + " — cthangover";
    if (canonicalLink) {
      canonicalLink.setAttribute("href", "https://cthangover.ru/docs/" + slug);
    }
    if (gitEl) gitEl.href = GIT_BASE + sourcePath(slug);
    setSideOpen(false);
    window.scrollTo(0, 0);
    if (frag) {
      var target = document.getElementById(frag);
      if (target) target.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  }

  function sourcePath(slug) {
    return slug + (container.lang === "en" ? ".md" : "." + container.lang + ".md");
  }

  function bindInternalLinks() {
    var links = container.querySelectorAll("a[href]");
    for (var i = 0; i < links.length; i++) {
      links[i].addEventListener("click", function (e) {
        var href = this.getAttribute("href");
        if (href && href.indexOf("#/docs/") === 0) {
          e.preventDefault();
          loadPage(href.slice(7));
        }
      });
    }
  }

  function updateChrome(slug) {
    var parts = slug.split("/");
    if (parts[parts.length - 1] === "index") parts.pop();
    var crumbs = "docs";
    for (var i = 0; i < parts.length; i++) crumbs += " / <b>" + esc(parts[i]) + "</b>";
    crumbsEl.innerHTML = crumbs;

    fallbackEl.hidden = container.lang === lang;
    metaEl.innerHTML =
      '<span class="f">▣ docs/' + esc(sourcePath(slug)) + "</span>" +
      '<span class="g">' + esc(t("built_from")) + " build-docs-index.py</span>" +
      "<span>" + container.lang.toUpperCase() + "</span>";

    var idx = -1;
    for (var j = 0; j < flat.length; j++) if (flat[j].slug === slug) idx = j;
    if (idx > 0) {
      pagerPrev.classList.remove("invisible");
      pagerPrev.onclick = function (e) { e.preventDefault(); loadPage(flat[idx - 1].slug); };
      pagerPrevT.textContent = nodeTitle(flat[idx - 1]);
    } else pagerPrev.classList.add("invisible");
    if (idx >= 0 && idx < flat.length - 1) {
      pagerNext.classList.remove("invisible");
      pagerNext.onclick = function (e) { e.preventDefault(); loadPage(flat[idx + 1].slug); };
      pagerNextT.textContent = nodeTitle(flat[idx + 1]);
    } else pagerNext.classList.add("invisible");

    renderTree(currentFilter());
  }

  /* ---------------- TOC + scrollspy ---------------- */
  function buildToc(heads) {
    var out = "";
    var n = 0;
    for (var i = 0; i < heads.length; i++) {
      if (heads[i].tagName === "H1") continue;
      var cls = heads[i].tagName === "H3" || heads[i].tagName === "H4" ? "l3" : "";
      out += '<a href="#/docs/' + currentPage + '#' + heads[i].id + '" class="' + cls + '" data-i="' + i + '">' + esc(heads[i].textContent) + "</a>";
      n++;
    }
    tocEl.innerHTML = out || '<span class="none">—</span>';
    if (!n) return;
    var links = tocEl.querySelectorAll("a");
    for (var j = 0; j < links.length; j++) {
      (function (a, k) {
        a.addEventListener("click", function (e) {
          e.preventDefault();
          writeRoute(currentPage, heads[k].id);
          heads[k].scrollIntoView({ behavior: "smooth", block: "start" });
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

  /* ---------------- дерево на телефоне ----------------
     На узком экране сайдбар стоит над статьёй, и ~60 ссылок дерева
     уталкивают текст за несколько экранов вниз — там дерево свёрнуто
     под кнопку и сворачивается после перехода на страницу. */
  function setSideOpen(open) {
    if (!sideEl || !sideToggle) return;
    sideEl.classList.toggle("open", open);
    sideToggle.setAttribute("aria-expanded", open ? "true" : "false");
  }

  function bindSideToggle() {
    if (!sideToggle) return;
    sideToggle.addEventListener("click", function () {
      setSideOpen(!sideEl.classList.contains("open"));
    });
  }

  /* ---------------- поиск ---------------- */
  function bindSearch() {
    if (!searchInput) return;
    searchInput.addEventListener("input", function () {
      if (searchClear) searchClear.classList.toggle("visible", searchInput.value.length > 0);
      clearTimeout(searchTimer);
      searchTimer = setTimeout(function () { renderTree(currentFilter()); }, 180);
    });
    if (searchClear) {
      searchClear.addEventListener("click", function () {
        searchInput.value = "";
        searchClear.classList.remove("visible");
        renderTree("");
        searchInput.focus();
      });
    }
    document.addEventListener("keydown", function (e) {
      if (e.key === "/" && document.activeElement !== searchInput && !/^(INPUT|TEXTAREA)$/.test(document.activeElement.tagName)) {
        e.preventDefault();
        setSideOpen(true);
        searchInput.focus();
      }
    });
  }

  /* ---------------- init ---------------- */
  document.addEventListener("DOMContentLoaded", function () {
    initHeaderChrome("docs");
    bindSearch();
    bindSideToggle();
    CTRender.configureMarked({
      base: function () { return currentPage || "index"; },
      href: function (page) {
        // Links to a specific translation keep their language on the website.
        var suffix = page.match(/\.([a-z]{2})$/);
        var explicitLang = suffix && suffix[1] !== "en" && LANGS.some(function (entry) {
          return entry[0] === suffix[1];
        }) ? suffix[1] : null;
        if (explicitLang) page = page.slice(0, -suffix[0].length);
        var route = (explicitLang ? "?lang=" + explicitLang : "") + "#/docs/";
        var variants = [];
        var dir = (currentPage || "index").split("/").slice(0, -1).join("/");
        if (dir && page.indexOf(dir + "/") === 0) {
          var rest = page.slice(dir.length + 1);
          variants.push(rest);
          var parent = dir.split("/").slice(0, -1).join("/");
          if (parent) variants.push(parent + "/" + rest);
        }
        var segs = page.split("/");
        if (segs.length > 2) variants.push(segs.slice(1).join("/")); /* автор промахнулся на один "../" */
        variants.push(page);
        var cands = [];
        for (var v = 0; v < variants.length; v++) {
          cands.push(variants[v]);
          if (!/\/index$/.test(variants[v])) cands.push(variants[v] + "/index");
        }
        for (var i = 0; i < cands.length; i++) {
          if (typeof docsIndex[cands[i]] === "string") return route + cands[i];
        }
        return route + page;
      },
    });
    window.addEventListener("hashchange", function () { loadPage(parseRoute()); });
    document.addEventListener("langchange", function () {
      loadPage(parseRoute());
    });
    window.addEventListener("load", function () {
      if (currentPage) CTRender.renderMermaid();
    });
    container.innerHTML = '<div class="docs-error">…</div>';
    CTRender.loadJson(INDEX_URL, function (data) {
      docsIndex = data;
      docsTree = data._tree || [];
      buildFlat(docsTree);
      renderTree(currentFilter());
      loadPage(parseRoute());
    }, function () {
      container.innerHTML = '<div class="docs-error">Failed to load <code>' + esc(INDEX_URL) + "</code></div>";
    });
  });
})();

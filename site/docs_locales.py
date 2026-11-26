"""Markdown filenames for documentation articles and their translations."""

# These are the non-English entries in LANGS in js/i18n.js.
TRANSLATION_LANGS = frozenset({"ru", "es", "zh", "ja", "ko", "vi"})


def split_doc_name(name):
    """Return (article basename, language) for a Markdown filename."""
    stem = name[:-len(".md")]
    basename, _, suffix = stem.rpartition(".")
    if basename and suffix in TRANSLATION_LANGS:
        return basename, suffix
    return stem, "en"

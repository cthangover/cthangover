# 모드 카탈로그와 저장소

게임은 온라인 JSON 카탈로그에서 모드와 컬렉션을 찾고, 설치 내역과 비교해 다운로드를 제공합니다. 카탈로그 서버를 여러 개 켤 수 있습니다.

## 카탈로그 문서

카탈로그에는 `catalog` 헤더, `mods` 배열과 선택적 `collections` 배열이 있습니다. 모드 ID는 `manifest.json`과 같습니다. 컬렉션 형식은 별도 문서를 참고합니다.

```json
{
  "catalog": { "version": 1, "updated_at": "2026-11-26T00:00:00Z" },
  "mods": [
    {
      "id": "example_mod",
      "name": "Example Mod",
      "version": "0.1.0",
      "categories": ["gameplay", "RPG"],
      "locale": [
        { "lang": "ru", "name": "Мод-пример", "description": "Пример записи каталога." }
      ],
      "downloads": [
        { "version": "0.1.0", "urls": ["https://example.com/mods/example_mod.zip"] }
      ]
    }
  ],
  "collections": []
}
```

| 필드 | 역할 |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `tags` | 릴리스 메타데이터와 검색 태그입니다. |
| `locale` | `locale`의 항목은 `lang`, `name`, `description`입니다. 요청 언어, 영어, 첫 항목 순으로 찾고 기본 필드를 사용합니다. |
| `categories`, `depends`, `conflicts_with` | 분류, 의존 버전, 카탈로그 충돌 정보입니다. 첫 분류가 주 분류입니다. |
| `icon_url`, `status`, `min_game_version`, `max_game_version` | 아이콘 URL, 공개 상태, 호환 버전 범위입니다. |
| `downloads` | 버전마다 미러 `urls`, `size_bytes`, `changelog`, `archive_sha256`, `install_sha256`을 지정할 수 있습니다. |

## 버전과 무결성

같은 ID에는 보통 최신 메타데이터를 사용하고 버전별로 미러를 합칩니다. ID와 버전이 같은데 알려진 콘텐츠 해시가 다르면 다른 변형으로 유지하고 충돌을 표시합니다. 새 버전은 업데이트입니다. 같은 버전의 설치 해시가 다르면 로컬 수정으로 표시될 수 있습니다.

`archive_sha256`은 ZIP 바이트를 검증합니다. `install_sha256`은 설치 경로와 내용을 검증하며, 파일별 해시를 대소문자를 무시한 경로순으로 결합합니다. 제공 설정의 `catalog_ignore_patterns`는 `.*`, `bin`, `obj`이고 코드 기본값은 `.*`입니다.

## 카탈로그 서버 설정

모드와 컬렉션의 카탈로그에서 소스를 추가, 편집하거나 끕니다. 경로가 없는 주소에는 `/v1/catalog`가 붙습니다. 초기 목록은 `config/mod_config.json`의 `catalog_urls`와 `catalog_token_files`에서 옵니다. 저장 뒤에는 `user://catalog_servers.json`이 적용됩니다. 새로 고침은 활성 소스를 요청합니다.

비공개 소스에는 발급된 키를 관리자에서 입력합니다. 키는 Base64URL 문자 1024개입니다. HTTPS 또는 리터럴 루프백 HTTP를 사용하고 설정한 카탈로그 URL에만 bearer를 보냅니다. 리디렉션은 끕니다. 새 키는 `user://catalog_keys/`에 저장되고 서버 목록에는 경로만 남습니다. 비공개 항목과 임시 URL은 메모리에 있습니다. 공개 캐시는 `user://catalog_cache.json`입니다.

## 내보내기와 게시

카탈로그 내보내기는 로컬 모드의 압축과 항목을 만듭니다. 모드나 컬렉션 게시로 권한이 있는 비공개 서버 섹션에 스냅샷을 보낼 수 있습니다. 대상을 고르고 동의 문구가 표시되면 검토합니다. 개발 폴더에서는 분류를 매니페스트에 먼저 저장할 수 있습니다.

로컬 빌드는 `python3 build_mod_releases.py --no-git --only=audio_base`로 실행합니다. 재현 가능한 ZIP, 개별 항목, `catalog.json`을 `releases/`에 씁니다. `--skip`, `--hosts`, `--out`으로 모드, 미러와 출력을 정합니다. `sync_mods.py`는 설정된 원격에도 게시할 수 있습니다.

- [컬렉션 패키지](../collections/)
- [모드 메타데이터와 분류](../metadata/)
- [카탈로그 설정](../configs/mod_config.md)
- [검색 스캐너](../../resources/scanners/)

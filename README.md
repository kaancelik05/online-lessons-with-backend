# Online Lessons Monorepo

## Kullanılan Teknolojiler
- Nx 22
- Angular 20 & Angular Material
- pnpm 8
- Node.js 20
- .NET SDK 8
- PostgreSQL & Docker Compose

## Gereksinimler
- Node.js >= 20.10.0
- pnpm >= 8.15.0
- .NET SDK 8.0.x
- Docker 24+

## Kurulum
```bash
git clone <repo-url>
cd online-lessons

./tools/bootstrap.sh
docker compose up -d
```

> `./tools/bootstrap.sh`, pnpm bağımlılıklarını yükler, Playwright ihtiyaçlarını indirir ve .NET projelerini restore eder. Docker servisleri ilk açılışta PostgreSQL’i hazırlayana kadar birkaç saniye bekletebilir; `docker compose logs database` ile hazır olduğunu doğrulayabilirsiniz.

## Geliştirme Komutları
```bash
# Angular uygulaması
pnpm nx serve web
pnpm nx test web
pnpm nx lint web
pnpm nx build web

# .NET API
cd apps/api
dotnet watch run
dotnet test
```

## Yardımcı Komutlar
```bash
pnpm nx format:check
pnpm nx graph
pnpm nx run-many --target=test --all
./tools/migrate.sh
```

## Yerel Scriptler
- `tools/bootstrap.sh`: Node, pnpm ve .NET bağımlılıklarını yükler; Playwright’ı hazırlar.
- `tools/migrate.sh`: EF Core migrasyonlarını PostgreSQL’e uygular (varsayılan bağlantı bilgilerini kullanır).
- `tools/cleanup.sh` *(varsa)*: Docker container’larını ve temp çıktıları temizlemek için kullanılabilir.

> Scriptleri çalıştırmadan önce yürütme izni yoksa `chmod +x tools/*.sh` komutu ile izin verin. Env değişkenleri `.env.local` gibi dosyalarda tutuluyorsa scriptleri çağırmadan önce shell üzerinde export etmeyi unutmayın.

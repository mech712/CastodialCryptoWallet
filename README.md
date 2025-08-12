# CastodialCryptoWallet

## Запуск проекта
Для запуска необходимы свободные порты 8080, 8081 для приложения и 5432 для базы данных.

```
git clone https://github.com/mech712/CastodialCryptoWallet.git
cd CastodialCryptoWallet
docker-compose.exe -f .\docker-compose.yml -f .\docker-compose.override.yml up
```
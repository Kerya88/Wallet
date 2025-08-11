docker build -t wallet-api:latest .

# вариант А: просто запустить (БД внутри контейнера, не сохраняется)
docker run --rm -p 8080:8080 wallet-api:latest

# вариант Б: с персистентной БД (монтируем том)
docker run --rm -p 8080:8080 \
  -v walletdb:/app/data \
  -e ConnectionStrings__Default="Data Source=/app/data/Wallet.db" \
  wallet-api:latest

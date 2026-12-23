# Minibank

A practice banking Web API built with ASP.NET Core 8, Entity Framework Core and SQLite.

## Features

- Registration and login with JWT tokens; passwords are stored as salted hashes
- Accounts in GEL, USD, EUR and RUB
- Card ordering, deposits, card-to-card transfers and transaction history
- Loans based on salary
- Exchange from GEL to another currency, using fixed example rates
- Users can open only their own accounts, cards and loans

## How to run

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd Minibank
dotnet run
```

Then open `/swagger` on the address shown in the terminal. The SQLite database is created automatically.

## How to try it

1. Register with `POST /api/Auth/register`, then log in with `POST /api/Auth/login`.
2. Copy the token, press **Authorize** in Swagger and paste it.
3. Create an account, order a card and make a deposit.

## Configuration

In development, a random JWT key is generated on every start. Anywhere else, set your own in the `Jwt__Key` environment variable (at least 32 characters). Do not commit it to the repository.

This is a learning project, not software for handling real money.

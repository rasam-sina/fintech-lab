# FinTech Lab

A small accounting playground for engineers building payment systems. Edit an event and follow both sides of the balance sheet. Each lesson has a question, editable inputs, an explanation and executable examples.

![Wallet balance sheet showing 945 in cash, 730 owed to a customer and 215 in equity](docs/demo.png)

[Mobile preview](docs/mobile.png) · [C# source](src/) · [Tests](tests/) · [CI workflow](.github/workflows/test.yml)

## Run locally

Install the **.NET 10 SDK**. The browser UI uses plain HTML, CSS and JavaScript. No database, credentials or separate frontend build is required.

```sh
git clone https://github.com/rasam-sina/fintech-lab.git
cd fintech-lab
dotnet run --project src -- --urls http://127.0.0.1:5211
```

Open [the local demo](http://127.0.0.1:5211) in your browser. The app keeps no saved sessions.

## Try it

Choose **The wallet balance**. Opening capital is 200. A customer deposits 1,000, withdraws 250 and pays a fee of 20. The bank charges the company 5.

| Line | Calculation | Result |
| --- | --- | ---: |
| Cash | 200 + 1,000 − 250 − 5 | 945 |
| Customer liability | 1,000 − 250 − 20 | 730 |
| Equity | 200 + 20 − 5 | 215 |

Increase the deposit by 100. Cash and the liability rise together while equity stays at 215. Switch to **Merchant settlement** and increase the payout. This time both cash and the payable fall.

## Lesson library

- [01 · The wallet balance](src/Lessons/01-wallet/Wallet.cs) explores customer claims, fees and a possible capital shortfall.
- [02 · Merchant settlement](src/Lessons/02-settlement/Settlement.cs) separates fee income from funds owed to a merchant.

[LessonCatalog](src/LessonCatalog.cs) discovers lessons at startup. The browser requests `GET /lessons` and submits a field map to `POST /lessons/{slug}`. Every run checks **assets = liabilities + equity**. Tests also check expected values, invalid inputs and the defaults for every registered lesson.

### Adding the next lesson

Follow [Adding lessons](ADDING-LESSONS.md). Drop a lesson class and its tests into a dedicated folder. Rebuild and restart to refresh the menu. No hand-maintained routing table is required.

## Run the tests

```sh
dotnet test tests --configuration Release
```

The xUnit suite uses synthetic inputs and runs without a server. The first restore downloads test packages from NuGet.

## Scope

Examples use fictional whole units. Each lesson defines its own assumptions and simplified events. There is no live balance, external account connection or financial advice.

## Usage

Published for portfolio review and local evaluation. See [LICENSE](LICENSE) for terms.

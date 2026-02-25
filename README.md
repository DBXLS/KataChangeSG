# ChangeSolution

Mini-projet .NET Web API + xUnit pour le rendu de monnaie (programmation dynamique).

## Lancer l'API
dotnet run --project Change.Api

## Lancer les tests
dotnet test

## Endpoint
POST /api/change
Payload:
{
  "price": 47,
  "paid": 100,
  "denominations": [2,5,10,20,50]
}

# Wybór postaci

Projekt pokazuje obiektowy model trzech klas postaci oraz testy jednostkowe MSTest. Szczegóły dokumentacji klas, właściwości i metod znajdują się w komentarzach XML bezpośrednio w plikach `.cs`.

## Model

- `Character` to abstrakcyjna klasa bazowa przechowująca nazwę, klasę, punkty życia i statystyki. Udostępnia polimorficzny atak `Attack()`, zmniejszanie zdrowia metodą `TakeDamage(int)` oraz opis `Describe()`.
- `Warrior`, `Mage` i `Rogue` ustawiają własne statystyki i obliczają obrażenia na podstawie odpowiednio siły, inteligencji i zręczności (każda wartość jest mnożona przez 2).
- `CharacterFactory.Create(CharacterClass, string?)` tworzy obiekt wskazanej klasy. Nieznana wartość klasy powoduje `ArgumentOutOfRangeException`.
- Ujemne obrażenia są odrzucane, a punkty życia nie spadają poniżej zera.

## Testy

Z katalogu `CharacterSelectTest` uruchom:

```bash
dotnet restore
dotnet test
```

Projekt korzysta z .NET 9 (`net9.0`), zgodnie z `global.json` i dostępnym SDK.

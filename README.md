# Zadanie 3.3 — Katalog na trzech ekranach i plik reguł (`AGENTS.md`)

Aplikacja katalogu filmów w Avalonia (.NET / C#) złożona z trzech ekranów (lista pozycji, szczegóły wybranej pozycji oraz formularz dodawania nowej pozycji) sterowanych wspólnym plikiem reguł [`AGENTS.md`](AGENTS.md) oraz z ręcznie dodanym przyciskiem „Policz” (`wlasna reka: przycisk policz`).

---

## 1. Wyniki sprawdzania pliku reguł w świeżych sesjach

- **Pierwsze sprawdzenie świeżą sesją (budowa 2. ekranu — `DetailsScreen`):** złamano **2 z 7 reguł**:
  1. Ogólnikowa reguła „Krótkie metody: jedna rzecz, jedna metoda” pozwoliła na rozrośnięcie się metody `LoadItems` powyżej 20 linii.
  2. Reguła „Bez dodatkowych bibliotek” była zbyt ogólna w kwestii mechanizmu wiązania danych (nie precyzowała wprost zakazu używania `{Binding}` / MVVM).
- **Ostatnie sprawdzenie świeżą sesją (budowa 3. ekranu — `AddItemScreen`, po przepisaniu `AGENTS.md`):** złamano **0 z 7 reguł** — po doprecyzowaniu konkretnego limitu 20 linii na metodę i jawnego zakazu `{Binding}` / MVVM agent spełnił wszystkie zasady bez powtarzania ich w prośbie.

---

## 2. Obsługa plików reguł w moim edytorze (Antigravity IDE)

- **Data sprawdzenia:** 2026-11-26
- **Źródło / dokumentacja:** Dokumentacja systemu personalizacji Antigravity (`Antigravity Customization System Guide — Rules`) oraz otwarty standard [`AGENTS.md`](https://agents.md/).
- **Jak nazywa się plik z zasadami projektu:** `GEMINI.md`, `AGENTS.md` oraz pliki reguł w `.agents/rules/*.md`.
- **Gdzie musi leżeć:** W głównym folderze repozytorium (katalogu zawierającym `.git`) lub w podkatalogu roboczym projektu — Antigravity skanuje katalogi hierarchicznie od bieżącego katalogu w górę aż do korzenia repozytorium (dodatkowo reguły globalne mogą leżeć w `~/.gemini/config/`).
- **Czy czyta `AGENTS.md`:** **Tak** — Antigravity IDE natywnie rozpoznaje i ładuje plik `AGENTS.md` (wspólny format utrzymywany przez Agentic AI Foundation, obsługiwany także przez inne narzędzia kodujące).

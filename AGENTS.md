# Katalog — zasady projektu

- Interfejs użytkownika (napisy, etykiety, komunikaty) wyłącznie po polsku; nazwy plików, klas, metod i pól wyłącznie po angielsku.
- Każdy ekran to osobna para plików `.axaml` i `.axaml.cs` bez używania `{Binding}` ani wzorca MVVM — właściwości kontrolek ustawiamy bezpośrednio w kodzie C#.
- Nie dodawaj do projektu żadnych pakietów NuGet ani klas spoza tego, co daje szablon `avalonia.app`.
- Dane wczytujemy i dopisujemy wyłącznie w pliku `dane/pozycje.txt` w formacie `tytuł;rok;ocena` (jedna linia na pozycję).
- Wszystkie pliki źródłowe i dane zapisujemy w kodowaniu UTF-8 bez BOM.
- Nie modyfikuj plików projektu, których zmiana nie wynika wprost z bieżącej prośby.
- Każda metoda wykonuje jedno zadanie i ma nie więcej niż 20 linii kodu.

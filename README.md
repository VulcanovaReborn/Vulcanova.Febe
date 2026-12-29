# Vulcanova.Febe

Serwer testowy (mock API) emulujący Vulcan UONET+ HEBE dla aplikacji Vulcanova. Zwraca przykładowe dane fikcyjnego ucznia, dzięki czemu aplikację można rozwijać i testować bez prawdziwego konta w dzienniku.

## Funkcje

- rejestracja urządzenia i lista kont,
- plan lekcji i zmiany w planie,
- frekwencja i usprawiedliwienia,
- oceny, średnie oraz oceny przewidywane i końcowe,
- sprawdziany, zadania domowe i uwagi,
- wiadomości i książka adresowa,
- szczęśliwy numerek i informacje o szkole.

Wysłane wiadomości, ich statusy i usprawiedliwienia są przechowywane w pamięci i znikają po restarcie serwera.

## Wymagania

- Git,
- Docker z Docker Compose **lub** .NET SDK 10.

## Uruchomienie

Pobierz repozytorium razem z submodułem [Vulcanova.Uonet](https://github.com/VulcanovaReborn/Vulcanova.Uonet):

```bash
git clone --recurse-submodules https://github.com/VulcanovaReborn/Vulcanova.Febe.git
cd Vulcanova.Febe
```

Następnie uruchom serwer za pomocą Dockera:

```bash
docker compose up --build
```

albo .NET SDK:

```bash
dotnet run --project Vulcanova.Febe --launch-profile http
```

Serwer będzie dostępny pod adresem <http://localhost:5263>.

## Połączenie z aplikacją

| Pole | Wartość |
| --- | --- |
| Bazowy URL instancji | `<adres serwera>/febe` |
| Symbol | dowolny zaczynający się od `!FEBE` |
| Token i PIN | dowolne |

Na telefonie lub emulatorze zamiast `localhost` może być potrzebny adres komputera w sieci lokalnej.

## Dokumentacja API

Lista najważniejszych endpointów znajduje się na stronie głównej serwera, a pełna dokumentacja Swagger pod adresem `/swagger`. Swagger jest dostępny tylko w środowisku `Development`, którego domyślnie używają oba powyższe sposoby uruchomienia.

## Obraz Dockera

```bash
docker build -f Vulcanova.Febe/Dockerfile -t vulcanova-febe .
docker run --rm -p 5263:8080 vulcanova-febe
```

Tak uruchomiony kontener działa w środowisku `Production`. Aby włączyć Swaggera, dodaj do `docker run` opcję `-e ASPNETCORE_ENVIRONMENT=Development`.

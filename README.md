# newton-biograf
Biograf- och bokningssystem — ÄMN/SYSS8 HT26

## Git-workflow och conventions

### Branch-namngivning
`feature/<namn>-<kort-beskrivning>`, t.ex. `feature/ehab-booking-api`, `feature/sanja-movie-list`.

### Commit-meddelanden
Vi använder [Conventional Commits](https://www.conventionalcommits.org/). Format: `<typ>: <kort beskrivning i imperativ form>`

| Typ        | Används för                                      |
|------------|---------------------------------------------------|
| `feat`     | Ny funktionalitet                                  |
| `fix`      | Bugfix                                             |
| `chore`    | Underhåll som inte påverkar funktionalitet (config, .gitignore, beroenden) |
| `docs`     | Dokumentation (README, kommentarer)                |
| `refactor` | Omstrukturering av kod utan ny funktionalitet      |
| `test`     | Nya eller ändrade tester                           |

Exempel: `feat: add seat selection to booking flow`, `fix: correct age rating filter in movie search`

### Pull requests
- Alla ändringar går via PR mot `main`, aldrig direkt push.
- Minst en godkänd granskning krävs innan merge.
- Håll PR:ar små och avgränsade till en funktion/uppgift.

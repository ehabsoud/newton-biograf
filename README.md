# newton-biograf
Cinema and booking system — ÄMN/SYSS8 HT26
## Git Workflow and Conventions
### Branch naming
`feature/<name>-<short-description>`, e.g. `feature/ehab-booking-api`, `feature/sania-movie-list`. Use `fix/` instead of `feature/` for bug fixes, e.g. `fix/ehab-age-rating-filter`.
### Branch strategy
- `main` — stable, fully working code only. Updated only when the group agrees to do so.
- `dev` — integration branch. All feature/fix branches are merged here first.
- Feature branches are created from `dev`, not from `main`.

Workflow for each change:
1. Create a branch from `dev` using the naming convention above.
2. Before opening a pull request, pull the latest `dev` into your branch and resolve any conflicts locally.
3. Open a pull request from your branch into `dev`.
4. Once the PR is merged, delete the branch — both on GitHub and locally.
5. `dev` is merged into `main` when the group agrees to do so.

If a merge conflict occurs, it is the responsibility of the branch owner to resolve it locally before pushing — never push unresolved conflicts or force-push over someone else's work.
### Commit messages
We use [Conventional Commits](https://www.conventionalcommits.org/). Format: `<type>: <short description in imperative form>`

| Type       | Used for                                                          |
|------------|--------------------------------------------------------------------|
| `feature`  | New functionality                                                  |
| `fix`      | Bug fix                                                             |
| `chore`    | Maintenance with no functional impact (config, .gitignore, dependencies) |
| `docs`     | Documentation (README, comments)                                   |
| `refactor` | Code restructuring without new functionality                       |
| `test`     | New or changed tests                                                |

Examples: `feature: add seat selection to booking flow`, `fix: correct age rating filter in movie search`
### Pull requests
- All changes go through a PR into `dev`, never a direct push.
- At least one approved review from someone other than the author is required before merging.
- Keep PRs small and scoped to a single feature or task.

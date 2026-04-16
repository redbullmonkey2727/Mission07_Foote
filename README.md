# Mission07_Foote — The Joel Hilton Film Collection (CRUD)

IS 413 – Hilton, Mission #7

Extends the Mission 6 app with full CRUD operations on Joel's movie collection,
styled with Bootstrap 5.

## Features

- **Home** — Title + Joel's headshot
- **Get to Know Joel** — Quick Wits + Baconsale links, clickable Baconsale photo
- **Movie List** — Bootstrap-styled table of every movie in the collection with Edit/Delete actions
- **Add Movie** — Form with server-side validation
- **Edit Movie** — Update any field on an existing movie
- **Delete Movie** — Confirmation page before removal

## Validation rules

Required fields: **Title, Year, Edited, CopiedToPlex** (plus Category).
`Year` must be **1888 or later** (the year the first movie was made).
`Notes` is capped at 25 characters.

## Tech

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core with SQLite
- Bootstrap 5 + Bootstrap Icons (via CDN)

## Running

1. Open `Mission07_Foote.csproj` in Rider
2. Hit the green ▶️ button — the pre-populated `Movies.sqlite` (420 movies) ships with the project and is copied to the build output automatically
3. Visit `https://localhost:7260`

## Author

Jonathan Foote — BYU Marriott School of Business

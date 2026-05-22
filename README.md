# Borealis 

A web application for reserving tickets for music festivals, built with ASP.NET Core 10 REST API and Blazor WebAssembly as a part of university course Designing advanced IT systems @ University Vizja in Warsaw.

## Tech Stack

- **Backend:** ASP.NET Core 10, C#
- **Frontend:** Blazor WebAssembly, C#
- **Communication:** REST API, JSON

## Features

- Browse available music festivals
- Reserve seats for a festival
- View and cancel reservations
- Full festival management via API (add, edit, delete)

## Prerequisites
- .Net 10 SDK
- Backend available at `http://localhost:5292`
- App available at `http://localhost:5161`
- 
> Both terminals must be running at the same time.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/events` | List all festivals |
| GET | `/api/events/{id}` | Get festival by ID |
| POST | `/api/events` | Add a new festival |
| PUT | `/api/events/{id}` | Update a festival |
| GET | `/api/events/{id}/reservations` | Get reservations for a festival |
| GET | `/api/reservations` | List all reservations |
| GET | `/api/reservations/{id}` | Get reservation by ID |
| POST | `/api/reservations` | Create a reservation |
| DELETE | `/api/reservations/{id}` | Cancel a reservation |

## Notes

Data is stored in memory — it resets on every restart. In a production environment, this would be replaced with a persistent database.

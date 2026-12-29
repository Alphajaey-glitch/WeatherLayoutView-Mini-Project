# Weather App with Layout Views

This is a little weather app I built while learning ASP.NET Core MVC. It shows the weather for London, New York and Paris, and you can click into any city for a closer look.

Don't plan your outfit around it, though. The data is hard-coded (and dated 2030).

## What it does

The home page shows a card for each city, coloured by temperature: blue if it's below 44°F, green from 44 to 74°F, and orange from 75°F up.

Click **Details** and you get that city's date, time and temperature. You can also type the address yourself, like `/weather/ldn`. Capital letters don't matter. If you enter a code that doesn't exist, the page tells you so.

## Why "Layout View"?

In the earlier version, each page carried its own `<html>`, `<head>` and stylesheet link. That's a lot of repeating yourself.

Now the shared parts live in one place:

- `_Layout.cshtml` is the frame around every page.
- `@RenderBody()` is where each page's own content goes.
- `_ViewStart.cshtml` tells every view to use that layout.
- `_ViewImports.cshtml` saves me from repeating the `@using` line.

Each view just sets its title and gets on with its job.

## Where things live

```
Controllers/WeatherController.cs
Models/CityWeather.cs
Views/
  Shared/_Layout.cshtml
  Weather/Index.cshtml
  Weather/City.cshtml
  _ViewImports.cshtml
  _ViewStart.cshtml
wwwroot/StyleSheet.css
Program.cs
```

## Running it

You'll need the .NET SDK. From the project folder, run:

```bash
dotnet run
```

Then open the address shown in your terminal.

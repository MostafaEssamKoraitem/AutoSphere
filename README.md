# AutoSphere

Check whether the workshop can reserve a part.

**Foundation preview** • ASP.NET Core 10 · Angular 21 · SQL Server

The sample uses synthetic data in memory. The [sprint plan](AGENTS.md), [task specifications](BACKLOG.md) and [tracker](TRACKER.md) describe the planned v0.1 release. No production data or external services are required.

## Run locally

Use .NET 10 SDK, Node 24 and npm. In terminal one from the repository root run

```sh
dotnet run --project backend --urls http://localhost:5202
```

In another terminal run

```sh
cd frontend
npm ci
npm start
```

Open http://localhost:4202 and choose **Run sample**. Expect **One kit available**. Run `python tests/smoke.py` from the root while the API is running. The frontend proxies /api to the local backend.

## Optional SQL fixture

Create a disposable database named `AutoSphereDemo` and apply [001_demo.sql](database/001_demo.sql) there. Set ConnectionStrings__Demo through your local secret store and use ASPNETCORE_ENVIRONMENT=Development. Restart the API. GET /api/v1/demo/count should return 1 after the first seed. Keep demo settings local. This isolated schema is separate from future EF migrations.

## Contributing

Start at [AS01](BACKLOG.md#as01). Follow [engineering rules](TEAM.md) and [review checklist](PR.md). Scope changes to one use case and include the task ID and evidence in the pull request.

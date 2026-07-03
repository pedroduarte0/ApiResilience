var builder = DistributedApplication.CreateBuilder(args);

var apiServer = builder.AddProject<Projects.ApiServer>("apiserver");

builder.AddProject<Projects.ApiClient>("apiclient")
    //.WithExternalHttpEndpoints()
    .WithReference(apiServer)
    .WaitFor(apiServer);

builder.Build().Run();

var builder = DistributedApplication.CreateBuilder(args);

var ApiServer = builder.AddProject<Projects.ApiServer>("ApiServer");

builder.Build().Run();

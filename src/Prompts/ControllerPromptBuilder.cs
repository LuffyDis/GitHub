using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MyApi.Prompts
{
    /// <summary>
    /// Represents an HTTP action to generate inside a controller.
    /// </summary>
    public class ActionDefinition
    {
        public string HttpMethod { get; set; } = "Get";        // Get, Post, Put, Delete, Patch
        public string ActionName { get; set; } = "GetAll";
        public string Route { get; set; } = "";                 // e.g. "{id}" for GetById
        public string ReturnType { get; set; } = "IActionResult";
        public string ReturnDtoType { get; set; } = "";         // e.g. "ProductDto"
        public bool IsCollection { get; set; } = true;
        public bool IsAsync { get; set; } = true;
        public List<ParameterDefinition> Parameters { get; set; } = new();
        public string? RequestBodyType { get; set; }            // e.g. "CreateProductRequest"
        public int SuccessStatusCode { get; set; } = 200;
    }

    public class ParameterDefinition
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "int";
        public string Source { get; set; } = "Route";           // Route, Query, Body, Header
    }

    /// <summary>
    /// Parameters that drive the dynamic prompt generation.
    /// </summary>
    public class ControllerPromptParameters
    {
        public string Namespace { get; set; } = "MyApi.Controllers";
        public string EntityName { get; set; } = "Product";
        public string RoutePrefix { get; set; } = "api/[controller]";
        public bool UseAuthorization { get; set; } = false;
        public string? AuthorizationPolicy { get; set; }
        public bool UseApiVersioning { get; set; } = false;
        public string? ApiVersion { get; set; }
        public string ServiceInterfaceName { get; set; } = "";
        public List<ActionDefinition> Actions { get; set; } = new();
        public bool UseFluentValidation { get; set; } = false;
        public bool UseMediatR { get; set; } = false;
        public bool GenerateSwaggerAnnotations { get; set; } = true;
    }

    /// <summary>
    /// Builds a natural-language prompt that an LLM can use to generate
    /// a complete C# API Controller class.
    /// </summary>
    public static class ControllerPromptBuilder
    {
        public static string Build(ControllerPromptParameters p)
        {
            if (string.IsNullOrWhiteSpace(p.ServiceInterfaceName))
                p.ServiceInterfaceName = $"I{p.EntityName}Service";

            var sb = new StringBuilder();

            // ── System context ──────────────────────────────────────────
            sb.AppendLine("You are an expert C# .NET developer.");
            sb.AppendLine("Generate ONLY the C# source code for the class described below.");
            sb.AppendLine("Do not add explanations, markdown fences, or comments outside the code.");
            sb.AppendLine();

            // ── Class description ───────────────────────────────────────
            sb.AppendLine("## Class to generate");
            sb.AppendLine();
            sb.AppendLine($"- **Type**: ASP.NET Core API Controller");
            sb.AppendLine($"- **Class name**: `{p.EntityName}sController`");
            sb.AppendLine($"- **Namespace**: `{p.Namespace}`");
            sb.AppendLine($"- **Base class**: `ControllerBase`");
            sb.AppendLine($"- **Route**: `[Route(\"{p.RoutePrefix}\")]`");
            sb.AppendLine($"- **Attributes**: `[ApiController]`");

            // Authorization
            if (p.UseAuthorization)
            {
                var authAttr = string.IsNullOrEmpty(p.AuthorizationPolicy)
                    ? "`[Authorize]`"
                    : $"`[Authorize(Policy = \"{p.AuthorizationPolicy}\")]`";
                sb.AppendLine($"- **Authorization**: {authAttr}");
            }

            // API Versioning
            if (p.UseApiVersioning && !string.IsNullOrEmpty(p.ApiVersion))
            {
                sb.AppendLine($"- **API Version**: `[ApiVersion(\"{p.ApiVersion}\")]`");
            }

            sb.AppendLine();

            // ── Dependency Injection ────────────────────────────────────
            sb.AppendLine("## Constructor & Dependencies");
            sb.AppendLine();
            if (p.UseMediatR)
            {
                sb.AppendLine("- Inject `IMediator` via constructor and store in a `private readonly` field.");
            }
            else
            {
                sb.AppendLine($"- Inject `{p.ServiceInterfaceName}` via constructor and store in a `private readonly` field.");
            }
            sb.AppendLine("- Inject `ILogger<" + p.EntityName + "sController>` via constructor.");
            sb.AppendLine();

            // ── Actions ─────────────────────────────────────────────────
            sb.AppendLine("## Actions");
            sb.AppendLine();

            foreach (var action in p.Actions)
            {
                sb.AppendLine($"### {action.ActionName}");
                sb.AppendLine();
                sb.AppendLine($"- **HTTP Method**: `[Http{action.HttpMethod}]`");

                if (!string.IsNullOrEmpty(action.Route))
                    sb.AppendLine($"- **Route template**: `\"{action.Route}\"`");

                // Parameters
                if (action.Parameters.Any())
                {
                    sb.AppendLine("- **Parameters**:");
                    foreach (var param in action.Parameters)
                    {
                        sb.AppendLine($"  - `{param.Type} {param.Name}` from `[From{param.Source}]`");
                    }
                }

                // Request body
                if (!string.IsNullOrEmpty(action.RequestBodyType))
                {
                    sb.AppendLine($"- **Request body**: `[FromBody] {action.RequestBodyType} request`");
                    if (p.UseFluentValidation)
                        sb.AppendLine("  - Assume FluentValidation handles validation automatically via the pipeline.");
                }

                // Return type
                var asyncPrefix = action.IsAsync ? "async Task<" : "";
                var asyncSuffix = action.IsAsync ? ">" : "";
                sb.AppendLine($"- **Return type**: `{asyncPrefix}{action.ReturnType}{asyncSuffix}`");

                if (p.GenerateSwaggerAnnotations && !string.IsNullOrEmpty(action.ReturnDtoType))
                {
                    var responseType = action.IsCollection
                        ? $"IEnumerable<{action.ReturnDtoType}>"
                        : action.ReturnDtoType;
                    sb.AppendLine($"- **ProducesResponseType**: `typeof({responseType})` with status `{action.SuccessStatusCode}`");
                }

                sb.AppendLine();
            }

            // ── Constraints ─────────────────────────────────────────────
            sb.AppendLine("## Constraints");
            sb.AppendLine();
            sb.AppendLine("- Use `using` directives at the top for all required namespaces.");
            sb.AppendLine("- Follow C# naming conventions (PascalCase for public members).");
            sb.AppendLine("- Use expression-bodied members where the body is a single statement.");
            sb.AppendLine("- Wrap service calls in try/catch only if explicitly requested.");
            sb.AppendLine("- Return appropriate HTTP status codes.");

            return sb.ToString();
        }
    }
}

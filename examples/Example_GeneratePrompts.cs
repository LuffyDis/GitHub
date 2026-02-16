using MyApi.Prompts;

namespace MyApi.Examples
{
    /// <summary>
    /// Shows how to use ControllerPromptBuilder to generate different prompts
    /// that an LLM will turn into complete C# controller classes.
    /// </summary>
    public static class ExampleGeneratePrompts
    {
        // ─────────────────────────────────────────────────────────────
        // Example 1 : Simple CRUD controller
        // ─────────────────────────────────────────────────────────────
        public static string SimpleCrud()
        {
            var parameters = new ControllerPromptParameters
            {
                Namespace = "MyApi.Controllers",
                EntityName = "Product",
                Actions = new()
                {
                    new ActionDefinition
                    {
                        HttpMethod = "Get",
                        ActionName = "GetAll",
                        ReturnDtoType = "ProductDto",
                        IsCollection = true
                    },
                    new ActionDefinition
                    {
                        HttpMethod = "Get",
                        ActionName = "GetById",
                        Route = "{id}",
                        ReturnDtoType = "ProductDto",
                        IsCollection = false,
                        Parameters = new()
                        {
                            new ParameterDefinition { Name = "id", Type = "int", Source = "Route" }
                        }
                    },
                    new ActionDefinition
                    {
                        HttpMethod = "Post",
                        ActionName = "Create",
                        RequestBodyType = "CreateProductRequest",
                        ReturnDtoType = "ProductDto",
                        IsCollection = false,
                        SuccessStatusCode = 201
                    },
                    new ActionDefinition
                    {
                        HttpMethod = "Put",
                        ActionName = "Update",
                        Route = "{id}",
                        RequestBodyType = "UpdateProductRequest",
                        Parameters = new()
                        {
                            new ParameterDefinition { Name = "id", Type = "int", Source = "Route" }
                        }
                    },
                    new ActionDefinition
                    {
                        HttpMethod = "Delete",
                        ActionName = "Delete",
                        Route = "{id}",
                        SuccessStatusCode = 204,
                        Parameters = new()
                        {
                            new ParameterDefinition { Name = "id", Type = "int", Source = "Route" }
                        }
                    }
                }
            };

            return ControllerPromptBuilder.Build(parameters);
        }

        // ─────────────────────────────────────────────────────────────
        // Example 2 : Secured controller with API versioning + MediatR
        // ─────────────────────────────────────────────────────────────
        public static string SecuredWithMediatR()
        {
            var parameters = new ControllerPromptParameters
            {
                Namespace = "MyApi.Controllers.V2",
                EntityName = "Order",
                UseAuthorization = true,
                AuthorizationPolicy = "AdminOnly",
                UseApiVersioning = true,
                ApiVersion = "2.0",
                UseMediatR = true,
                UseFluentValidation = true,
                Actions = new()
                {
                    new ActionDefinition
                    {
                        HttpMethod = "Get",
                        ActionName = "GetAll",
                        ReturnDtoType = "OrderDto",
                        IsCollection = true,
                        Parameters = new()
                        {
                            new ParameterDefinition { Name = "page", Type = "int", Source = "Query" },
                            new ParameterDefinition { Name = "pageSize", Type = "int", Source = "Query" }
                        }
                    },
                    new ActionDefinition
                    {
                        HttpMethod = "Post",
                        ActionName = "Create",
                        RequestBodyType = "CreateOrderCommand",
                        ReturnDtoType = "OrderDto",
                        IsCollection = false,
                        SuccessStatusCode = 201
                    }
                }
            };

            return ControllerPromptBuilder.Build(parameters);
        }

        // ─────────────────────────────────────────────────────────────
        // Example 3 : Minimal read-only controller
        // ─────────────────────────────────────────────────────────────
        public static string ReadOnly()
        {
            var parameters = new ControllerPromptParameters
            {
                Namespace = "MyApi.Controllers",
                EntityName = "Category",
                GenerateSwaggerAnnotations = false,
                Actions = new()
                {
                    new ActionDefinition
                    {
                        HttpMethod = "Get",
                        ActionName = "GetAll",
                        ReturnDtoType = "CategoryDto",
                        IsCollection = true
                    }
                }
            };

            return ControllerPromptBuilder.Build(parameters);
        }
    }
}

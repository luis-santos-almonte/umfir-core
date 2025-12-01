using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UMFIR.Web.Host.Startup
{
    /// <summary>
    /// Filtro personalizado para manejar file uploads en Swagger
    /// </summary>
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var fileUploadMime = "multipart/form-data";
            
            // Buscar parámetros con [FromForm]
            var formParameters = context.ApiDescription.ParameterDescriptions
                .Where(paramDesc => paramDesc.Source?.Id == "Form")
                .ToList();

            if (formParameters.Any())
            {
                // Remover parámetros existentes que causen problemas
                var parametersToRemove = operation.Parameters
                    .Where(param => formParameters.Any(fp => fp.Name.Equals(param.Name, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                foreach (var param in parametersToRemove)
                {
                    operation.Parameters.Remove(param);
                }

                // Configurar request body para multipart/form-data
                var properties = new Dictionary<string, OpenApiSchema>();

                foreach (var param in formParameters)
                {
                    // Manejar IFormFile o List<IFormFile>
                    if (param.Type == typeof(IFormFile))
                    {
                        properties[param.Name] = new OpenApiSchema
                        {
                            Type = "string",
                            Format = "binary"
                        };
                    }
                    else if (param.Type == typeof(List<IFormFile>) || IsListOfIFormFile(param.Type))
                    {
                        properties[param.Name] = new OpenApiSchema
                        {
                            Type = "array",
                            Items = new OpenApiSchema
                            {
                                Type = "string",
                                Format = "binary"
                            }
                        };
                    }
                    else if (param.Type == typeof(string))
                    {
                        // Parámetros string con [FromForm]
                        properties[param.Name] = new OpenApiSchema
                        {
                            Type = "string"
                        };
                    }
                }

                operation.RequestBody = new OpenApiRequestBody
                {
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        [fileUploadMime] = new OpenApiMediaType
                        {
                            Schema = new OpenApiSchema
                            {
                                Type = "object",
                                Properties = properties,
                                Required = formParameters
                                    .Where(param => param.IsRequired)
                                    .Select(param => param.Name)
                                    .ToHashSet()
                            }
                        }
                    }
                };
            }
        }

        /// <summary>
        /// Verifica si un tipo es List&lt;IFormFile&gt; de manera segura
        /// </summary>
        private static bool IsListOfIFormFile(Type type)
        {
            if (type == null || !type.IsGenericType)
                return false;

            try
            {
                var genericTypeDef = type.GetGenericTypeDefinition();
                if (genericTypeDef != typeof(List<>))
                    return false;

                var genericArgs = type.GetGenericArguments();
                return genericArgs.Length == 1 && genericArgs[0] == typeof(IFormFile);
            }
            catch
            {
                return false;
            }
        }
    }
}
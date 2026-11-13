using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Language.CSharp
{
    public static class CSharpAGGridExporter
    {

        public static string GetColumnsJson(string classSource)
        {
            var syntaxTree = CSharpSyntaxTree.ParseText(classSource);
            var root = syntaxTree.GetRoot();

            var classDeclaration = root
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
                .FirstOrDefault();

            if (classDeclaration == null)
                throw new Exception("Sınıf bulunamadı!");

            var columns = classDeclaration.Members
                .OfType<PropertyDeclarationSyntax>()
                .Select(p =>
                {
                    string name = p.Identifier.Text;
                    string type = p.Type.ToString()
                        .Replace("?", "")
                        .Split('.')
                        .Last();

                    return new
                    {
                        Field = char.ToLowerInvariant(name[0]) + name[1..],
                        Width = 110,
                        Filter = GetFilter(type),
                        Hide = false,
                        HeaderName = name
                    };
                })
                .ToList();

            return JsonSerializer.Serialize(columns, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        private static string GetFilter(string type)
        {
            return type switch
            {
                "string" or "String" or "Guid"
                    => "agTextColumnFilter",

                "DateTime" or "DateTimeOffset" or "DateOnly"
                    => "agDateColumnFilter",

                "bool" or "Boolean"
                    => "agSetColumnFilter",

                "int" or "Int32" or "Int64" or "long"
                or "short" or "Int16" or "byte" or "Byte"
                or "decimal" or "Decimal"
                or "double" or "Double"
                or "float" or "Single"
                    => "agNumberColumnFilter",

                _ => "agTextColumnFilter"
            };
        }
    }
}

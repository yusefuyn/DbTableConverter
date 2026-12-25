using Entities;
using Language.Main;

namespace Language.CSharp
{
    public class CSharpConverter : ILanguageConverter
    {
        Options options;

        public CSharpConverter(Options options)
        {
            this.options = options;
        }

        public string ConvertToCode(TableClass table)
        {
            return CSharpCodeGenerate(table);
        }


        private string CSharpCodeGenerate(TableClass tableClasses)
        {
            string code = "";
            code +=
                "using System;" + Environment.NewLine +
                "using System.ComponentModel.DataAnnotations.Schema;" + Environment.NewLine +
                "using System.ComponentModel.DataAnnotations;" + Environment.NewLine +
                "using System.Collections.Generic;" + Environment.NewLine;
            options.UsingsName.ForEach(us =>
            {
                code += $"\n{us}" + Environment.NewLine;
            });
            code += "// AutoGenerate V0.2" + Environment.NewLine;

            code += "namespace " + options.NameSpace + "{" + Environment.NewLine;
            code += $"    [Table(\"{tableClasses.TableName}\")]" + Environment.NewLine;

            options.Attributes.ForEach(att =>
            {
                code += $"    [{att}]" + Environment.NewLine;
            });
            code += "    public class " + tableClasses.TableName + Environment.NewLine +
                    "    {" + Environment.NewLine;
            tableClasses.Columns.ForEach(x =>
            {
                options.Attributes.ForEach(attr =>
                {
                    code += $"        {attr}" + Environment.NewLine;
                });
                code += $"        [Column(\"{x.TableColumnName}\")]" + Environment.NewLine;
                code += AddPropertyToCode(x);
            });
            code += "    }" + Environment.NewLine + "}";

            return code;
        }

        private string AddPropertyToCode(ColumnClass x)
        {
            string returned = "";

            if (x.IsIdentity)
                returned += "        [Key]" + Environment.NewLine;
            if (x.MaxLength > 0 && options.MaximumMinimumActive)
                returned += "        [MaxLength(" + x.MaxLength + ")]" + Environment.NewLine;
            returned += "        public " + DBTypeConvertToCode(x) + " " + x.ColumnName + " { get; set; }" + Environment.NewLine;

            return returned;
        }


        private string DBTypeConvertToCode(ColumnClass dataType)
        {
            switch (dataType.DataType)
            {
                case ColumnTypeEnum.String:
                    if (options.AllFeaturesIsNullable)
                        return "string?";

                    if (dataType.IsNullable)
                        return "string?";

                    return "string";

                case ColumnTypeEnum.Character:
                    if (options.AllFeaturesIsNullable)
                        return "string?";

                    if (dataType.IsNullable)
                        return "string?";

                    return "string";

                case ColumnTypeEnum.Integer:
                    if (options.AllFeaturesIsNullable)
                        return "int?";

                    if (dataType.IsNullable)
                        return "int?";

                    return "int";

                case ColumnTypeEnum.SmallInteger:
                    if (options.AllFeaturesIsNullable)
                        return "int?";

                    if (dataType.IsNullable)
                        return "int?";

                    return "int";

                case ColumnTypeEnum.BigInteger:
                    if (options.AllFeaturesIsNullable)
                        return "float?";

                    if (dataType.IsNullable)
                        return "float?";

                    return "float";

                case ColumnTypeEnum.Byte:
                    if (options.AllFeaturesIsNullable)
                        return "byte?";

                    if (dataType.IsNullable)
                        return "byte?";

                    return "byte";


                case ColumnTypeEnum.Bit:
                    if (options.AllFeaturesIsNullable)
                        return "bool?";

                    if (dataType.IsNullable)
                        return "bool?";

                    return "bool";

                case ColumnTypeEnum.Boolean:
                    if (options.AllFeaturesIsNullable)
                        return "bool?";

                    if (dataType.IsNullable)
                        return "bool?";

                    return "bool";


                case ColumnTypeEnum.Decimal:
                    if (options.AllFeaturesIsNullable)
                        return "decimal?";

                    if (dataType.IsNullable)
                        return "decimal?";

                    return "bool";


                case ColumnTypeEnum.Float:
                    if (options.AllFeaturesIsNullable)
                        return "float?";

                    if (dataType.IsNullable)
                        return "float?";

                    return "float";

                case ColumnTypeEnum.Double:
                    if (options.AllFeaturesIsNullable)
                        return "double?";

                    if (dataType.IsNullable)
                        return "double?";

                    return "double";


                case ColumnTypeEnum.Date:
                    if (options.AllFeaturesIsNullable)
                        return "DateTime?";

                    if (dataType.IsNullable)
                        return "DateTime?";

                    return "DateTime";

                case ColumnTypeEnum.Time:
                    if (options.AllFeaturesIsNullable)
                        return "DateTime?";

                    if (dataType.IsNullable)
                        return "DateTime?";

                    return "DateTime";
                case ColumnTypeEnum.DateTime:
                    if (options.AllFeaturesIsNullable)
                        return "DateTime?";

                    if (dataType.IsNullable)
                        return "DateTime?";

                    return "DateTime";
                default:
                    return "";
            }
        }
    }
}

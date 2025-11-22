//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
using System;
using System.CodeDom.Compiler;
using Microsoft.CSharp;
using System.Reflection;



   
public class CodeLabHandler
    {
    public string ExecuteCode(string code)
    {
        if (string.IsNullOrEmpty(code))
        {
            return "No code provided or code is null.";
        }

        // الكود الأساسي لبرنامج صغير
        string codeTemplate = @"
    using System;
    public class DynamicCode
    {
        public string Execute()
        {
            // هنا يتم إدراج الكود
            return ""{0}"";
        }
    }";

        try
        {
            // إدراج الكود المدخل
            string finalCode = string.Format(codeTemplate, code.Replace("{", "{{").Replace("}", "}}"));

            // تجميع الكود
            CSharpCodeProvider codeProvider = new CSharpCodeProvider();
            CompilerParameters parameters = new CompilerParameters
            {
                GenerateInMemory = true,
                GenerateExecutable = false
            };

            CompilerResults results = codeProvider.CompileAssemblyFromSource(parameters, finalCode);

            // التحقق من وجود أخطاء في التجميع
            if (results.Errors.HasErrors)
            {
                return "Error in code compilation.";
            }

            // تشغيل الكود المجمع
            Assembly assembly = results.CompiledAssembly;
            Type programType = assembly.GetType("DynamicCode");
            object obj = Activator.CreateInstance(programType);
            MethodInfo method = programType.GetMethod("Execute");

            try
            {
                string output = (string)method.Invoke(obj, null);
                return output;
            }
            catch (Exception ex)
            {
                return "Error executing code: " + ex.Message;
            }
        }
        catch (Exception ex)
        {
            return "Error processing code: " + ex.Message;
        }
    }

    //public string ExecuteCode(string code)
    //{
    //    // الكود الأساسي لبرنامج صغير
    //    string codeTemplate = @"
    //using System;
    //public class DynamicCode
    //{
    //    public string Execute()
    //    {
    //        // هنا يتم إدراج الكود
    //        return ""{0}"";
    //    }
    //}";

    //    // إدراج الكود المدخل
    //    string finalCode = string.Format(codeTemplate, code.Replace("{", "{{").Replace("}", "}}"));

    //    // تجميع الكود
    //    CSharpCodeProvider codeProvider = new CSharpCodeProvider();
    //    CompilerParameters parameters = new CompilerParameters
    //    {
    //        GenerateInMemory = true,
    //        GenerateExecutable = false
    //    };

    //    CompilerResults results = codeProvider.CompileAssemblyFromSource(parameters, finalCode);

    //    // التحقق من وجود أخطاء في التجميع
    //    if (results.Errors.HasErrors)
    //    {
    //        return "Error in code compilation.";
    //    }

    //    // تشغيل الكود المجمع
    //    Assembly assembly = results.CompiledAssembly;
    //    Type programType = assembly.GetType("DynamicCode");
    //    object obj = Activator.CreateInstance(programType);
    //    MethodInfo method = programType.GetMethod("Execute");

    //    try
    //    {
    //        string output = (string)method.Invoke(obj, null);
    //        return output;
    //    }
    //    catch (Exception ex)
    //    {
    //        return "Error executing code: " + ex.Message;
    //    }
    //}

    //public string ExecuteCode(string code)
    //{
    //    // الكود الأساسي لبرنامج صغير
    //    string codeTemplate = @"
    //using System;
    //public class DynamicCode
    //{
    //    public string Execute()
    //    {
    //        // هنا يتم إدراج الكود
    //        return {0};
    //    }
    //}";

    //    // إدراج الكود المدخل
    //    string finalCode = string.Format(codeTemplate, code);

    //    // تجميع الكود
    //    CSharpCodeProvider codeProvider = new CSharpCodeProvider();
    //    CompilerParameters parameters = new CompilerParameters
    //    {
    //        GenerateInMemory = true,
    //        GenerateExecutable = false
    //    };

    //    CompilerResults results = codeProvider.CompileAssemblyFromSource(parameters, finalCode);

    //    // التحقق من وجود أخطاء في التجميع
    //    if (results.Errors.HasErrors)
    //    {
    //        return "Error in code compilation.";
    //    }

    //    // تشغيل الكود المجمع
    //    Assembly assembly = results.CompiledAssembly;
    //    Type programType = assembly.GetType("DynamicCode");
    //    object obj = Activator.CreateInstance(programType);
    //    MethodInfo method = programType.GetMethod("Execute");

    //    try
    //    {
    //        string output = (string)method.Invoke(obj, null);
    //        return output;
    //    }
    //    catch (Exception ex)
    //    {
    //        return "Error executing code: " + ex.Message;
    //    }
}



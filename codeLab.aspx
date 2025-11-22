<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="codeLab.aspx.cs" Inherits="CodeLab.codeLab" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


   
    <style>
        .content-container {
            display: flex;
            height: calc(100vh - 60px); /* تعديل الارتفاع لحساب الهامش العلوي */
            overflow: hidden; /* منع التمرير الأفقي */
        }
        .guide-container, .editor-container {
            width: 50%;
            padding: 20px;
            overflow-y: auto;
        }
        .guide-container {
            background-color: #f9f9f9;
            border-right: 1px solid #ddd;
        }
        .editor-container {
            background-color: #fff;
            display: flex;
            flex-direction: column;
        }
        #editor {
            flex-grow: 1; /* اجعل المحرر يشغل المساحة المتبقية */
            border: 1px solid #ddd;
            border-radius: 5px;
            height: 0; /* إعادة تعيين الارتفاع للسماح لـ flex-grow بالتحكم */
        }
        button {
            margin-top: 10px;
            padding: 10px;
            background-color: #4CAF50;
            color: white;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            align-self: flex-start; /* ضمان وضع الزر على اليسار */
        }
        button:hover {
            background-color: #45a049;
        }
        .output {
            margin-top: 20px;
            white-space: pre-wrap;
            background-color: #f4f4f4;
            padding: 10px;
            border-radius: 5px;
        }
    </style>

    <div class="content-container">
        <!-- قسم الإرشادات -->
        <div class="guide-container">
            <h2>Guide Lab</h2>
            <p>هنا يمكن تقديم تعليمات وإرشادات مختلفة للطلاب لاتباعها أثناء كتابة أكوادهم. يمكن تضمين أمثلة كود، شرح، وأي معلومات أخرى ذات صلة.</p>
            <p>مثال:</p>
            <pre>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
            </pre>
        </div>

        <!-- قسم محرر الكود -->
        <div class="editor-container">
            <h2>Code Editor</h2>
            <div id="editor">
               <%-- <asp:Button ID="btnRunCode" runat="server" OnClick="btnRunCode_Click" Text="Run code" />
            </div>--%>
            <button onclick="runCode()">Run Code</button>
            <div class="output" id="output"></div>
        </div>
    </div>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.33.0/min/vs/loader.min.js"></script>
    <script>
        var editor;

        require.config({ paths: { 'vs': 'https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.33.0/min/vs' } });
        require(['vs/editor/editor.main'], function () {
            editor = monaco.editor.create(document.getElementById('editor'), {
                value: [
                    'class Program {',
                    '    static void Main(string[] args) {',
                    '        Console.WriteLine("Hello, World!");',
                    '    }',
                    '}'
                ].join('\n'),
                language: 'csharp',
                theme: 'vs-dark'
            });
        });

        //async function runCode() {
        //    const code = editor.getValue();
        //    const response = await fetch("CodeLab.aspx", {
        //        method: "POST",
        //        headers: {
        //            "Content-Type": "application/x-www-form-urlencoded"
        //        },
        //        body: `code=${encodeURIComponent(code)}`
        //    });
        //    const result = await response.text();
        //    document.getElementById("output").innerText = result;
        //}
        async function runCode() {
            const code = editor.getValue(); // الحصول على الكود من المحرر
            try {
                const response = await fetch("CodeLab.aspx", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/x-www-form-urlencoded"
                    },
                    body: `code=${encodeURIComponent(code)}`
                });
                if (!response.ok) {
                    throw new Error('Network response was not ok');
                }
                const result = await response.text();
                document.getElementById("output").innerText = result;
            } catch (error) {
                console.error('There was a problem with the fetch operation:', error);
                document.getElementById("output").innerText = 'Error executing code';
            }
        }
    </script>
    </div>
</asp:Content>

   



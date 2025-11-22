# CodeLab – Interactive C# Training Lab

## 📌 Overview
CodeLab is an interactive web-based training lab designed for students to practice C# programming directly in the browser.  
It provides a guided learning environment where students can write C# code, execute it, and immediately view the output.

The interface consists of two main sections:

- **Guide Lab (Left Panel)**  
  A written instructional area in Arabic that explains the concept, provides examples, and guides students while coding.

- **Code Editor (Right Panel)**  
  A browser-based editor where students can type C# code and click **Run Code** to execute it.

## 🛠 How It Works
When the user clicks **Run Code**:

1. The page performs a PostBack.
2. The typed code is retrieved from `Request.Form["code"]`.
3. The code is passed to a backend handler class: `CodeLabHandler.ExecuteCode(code)`.
4. The handler executes the code on the server.
5. The output is returned and displayed to the user.

This design simulates a small online coding environment suitable for practicing programming basics.

## ⚠️ Important Note
This version of CodeLab runs entirely on a local ASP.NET Web Forms environment (IIS Express).  
It does not use any cloud services or remote execution.  
It is intended as a self-contained local training lab.

## 🛠 Technologies Used
- ASP.NET Web Forms (`System.Web.UI.Page`)
- C#
- HTML, CSS, JavaScript
- Custom execution handler (`CodeLabHandler`)
- Visual Studio (IIS Express)

## 🎯 Key Features
- In-browser C# code editor.
- Real-time code execution and output.
- Arabic instructional content.
- Example code included.
- Suitable for learning, training, or classroom demos.

## 🚀 How to Run Locally
1. Open the solution in Visual Studio.
2. Restore NuGet packages if needed.
3. Ensure IIS Express is configured.
4. Run the project and open the `codeLab.aspx` page.
5. Write C# code in the editor and click **Run Code**.

## 👩‍💻 Author
Soha Abd Al-Rahman Saad Fattah

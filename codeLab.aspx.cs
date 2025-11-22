using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CodeLab
{
    public partial class codeLab : System.Web.UI.Page
{
    //public partial class codeLab : Page
    //{
    protected void Page_Load(object sender, EventArgs e)
            {
                if (IsPostBack)
                {
                    string code = Request.Form["code"];
                    // استدعاء كلاس CodeLabHandler لتنفيذ الكود المدخل
                    CodeLabHandler handler = new CodeLabHandler();
                    string result = handler.ExecuteCode(code);
                    Response.Clear();
                    Response.Write(result);
                    Response.End();
                }
            }

        
        }
    }




//       if (IsPostBack)
//    {
//        string code = Request.Form["code"];
//        // مثال لفكرة معالجة الكود
//        CodeLabHandler handler = new CodeLabHandler();
//        string result = handler.ExecuteCode(code);
//        Response.Clear();
//        Response.Write(result);
//        Response.End();
//    }
//}

   
  

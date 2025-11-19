using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;
using System.IO;


namespace EcommerceWebsites.ADMIN
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=F:\asp.net\EcommerceWebsites\EData.mdb");
        OleDbCommand cmd;
        string str;
      
        OleDbDataAdapter da = new OleDbDataAdapter();
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                bnd();
            }
        }

        void bnd()
        {
            con.Open();
            str = "select * from TblUserData";
            da = new OleDbDataAdapter(str, con);
            da.Fill(ds);

            GridView1Customer.DataSource = ds;
            GridView1Customer.DataBind();
            con.Close();
        }
    }
}
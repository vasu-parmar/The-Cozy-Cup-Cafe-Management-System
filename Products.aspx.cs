using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Member_Products : System.Web.UI.Page
{ DS_PRODUCT.PRODUCTMST_SELECTDataTable PDT = new DS_PRODUCT.PRODUCTMST_SELECTDataTable();
    DS_PRODUCTTableAdapters.PRODUCTMST_SELECTTableAdapter PAdapter = new DS_PRODUCTTableAdapters.PRODUCTMST_SELECTTableAdapter();
   
    protected void Page_Load(object sender, EventArgs e)
    {
         if (Page.IsPostBack == false)
        {
            string idd = Request.QueryString["id"].ToString();
            if (idd == "1")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Hot Coffee");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "2")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Chaat & Street Style");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            
            }
            else if (idd == "3")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Indian Tea Specials");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "4")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Fresh Coolers & Mocktails");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "5")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Bakery & Bakes");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "6")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Indian Snacks & Café Bites");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "7")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Healthy Corner");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "8")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Cold Coffee & Shakes");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }
            else if (idd == "9")
            {
                PDT = PAdapter.SELECT_BY_CNAME("Cafe Meals");
                DataList1.DataSource = PDT;
                DataList1.DataBind();
            }

          
        }
    }
    protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
    {

        Session["vid"] = e.CommandArgument.ToString();
        Response.Redirect("View.aspx");
    }
}
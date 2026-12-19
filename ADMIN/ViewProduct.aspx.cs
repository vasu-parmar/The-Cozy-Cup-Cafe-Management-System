using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

public partial class ADMIN_ViewProduct : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["USERMSTConnectionString"].ConnectionString);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindGrid();
        }
    }

    public void BindGrid()
    {
        try
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM [ProductMst]", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
            lblcnt.Text = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
        }
    }

    protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView1.EditIndex = e.NewEditIndex;
        BindGrid();
    }

    protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView1.EditIndex = -1;
        BindGrid();
    }

    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        try
        {
            
            int productId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            
            string productName = ((TextBox)GridView1.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
            string price = ((TextBox)GridView1.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
            string detail = ((TextBox)GridView1.Rows[e.RowIndex].Cells[5].Controls[0]).Text;

            SqlCommand cmd = new SqlCommand("UPDATE ProductMst SET pname=@pname, price=@price, detail=@detail WHERE pid=@pid", con);
            cmd.Parameters.AddWithValue("@pname", productName);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@detail", detail);
            cmd.Parameters.AddWithValue("@pid", productId);

            if (con.State == ConnectionState.Closed) con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            GridView1.EditIndex = -1;
            BindGrid();

            Response.Write("<script>alert('Product updated successfully!');</script>");
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Update Error: " + ex.Message + "');</script>");
        }
    }

    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        try
        {
            int productId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
            SqlCommand cmd = new SqlCommand("DELETE FROM ProductMst WHERE pid=@pid", con);
            cmd.Parameters.AddWithValue("@pid", productId);

            if (con.State == ConnectionState.Closed) con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            BindGrid();
            Response.Write("<script>alert('Product deleted successfully!');</script>");
        }
        catch (Exception ex)
        {
            Response.Write("<script>alert('Delete Error: " + ex.Message + "');</script>");
        }
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        BindGrid();
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
    }
}
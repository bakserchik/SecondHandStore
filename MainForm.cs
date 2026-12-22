using SecondHandStore.Data;
using SecondHandStore.Models;

namespace SecondHandStore.UI;

public class MainForm : Form
{
    private readonly ProductRepository repository = new();
    private readonly DataGridView grid = new();
    private readonly TextBox name = new(), category = new(), size = new(), color = new(), condition = new(), price = new(), quantity = new(), material = new(), season = new(), search = new();
    private readonly Label status = new();

    public MainForm()
    {
        Text = "Second Hand Store — керування магазином";
        Width = 1120; Height = 720; StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(247, 246, 242);
        BuildUi(); LoadProducts();
    }

    private void BuildUi()
    {
        var header = new Label { Text="SECOND HAND STORE", Dock=DockStyle.Top, Height=62,
            Font=new Font("Segoe UI",20,FontStyle.Bold), ForeColor=Color.White,
            BackColor=Color.FromArgb(47,72,61), TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(20,0,0,0)};
        Controls.Add(header);
        var panel = new Panel { Dock=DockStyle.Left, Width=330, Padding=new Padding(16), BackColor=Color.White };
        Controls.Add(panel);
        var fields = new (string,TextBox)[] { ("Назва",name),("Категорія",category),("Розмір",size),("Колір",color),
            ("Стан",condition),("Ціна (PLN)",price),("Кількість",quantity),("Матеріал",material),("Сезон",season) };
        int y=12;
        foreach(var (label,box) in fields)
        {
            panel.Controls.Add(new Label { Text=label,Left=12,Top=y,Width=110,Height=25,Font=new Font("Segoe UI",9) });
            box.Left=125; box.Top=y-2; box.Width=170; box.Height=25;
            panel.Controls.Add(box); y+=38;
        }
        var add=MakeButton("Додати",12,y,88,()=>AddProduct());
        var update=MakeButton("Зберегти",108,y,88,()=>UpdateProduct());
        var delete=MakeButton("Видалити",204,y,88,()=>DeleteProduct());
        panel.Controls.AddRange(new Control[]{add,update,delete});
        var right = new Panel { Dock=DockStyle.Fill, Padding=new Padding(18) }; Controls.Add(right);
        search.SetBounds(0,8,260,30); search.PlaceholderText="Пошук за назвою / категорією";
        var find=MakeButton("Знайти",270,6,90,()=>LoadProducts(search.Text));
        var all=MakeButton("Усі товари",368,6,110,()=>{search.Clear();LoadProducts();});
        right.Controls.AddRange(new Control[]{search,find,all});
        grid.SetBounds(0,52,730,520); grid.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
        grid.ReadOnly=true; grid.AllowUserToAddRows=false; grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor=Color.White;
        grid.SelectionChanged += (_,_) => FillFields();
        right.Controls.Add(grid);
        status.Text="Готово"; status.Dock=DockStyle.Bottom; status.Height=32; status.TextAlign=ContentAlignment.MiddleLeft;
        right.Controls.Add(status);
    }

    private Button MakeButton(string text,int x,int y,int w,Action action)
    {
        var b=new Button {Text=text,Left=x,Top=y,Width=w,Height=32,BackColor=Color.FromArgb(47,72,61),
            ForeColor=Color.White,FlatStyle=FlatStyle.Flat}; b.FlatAppearance.BorderSize=0;
        b.Click+=(_,_)=>action(); return b;
    }

    private void LoadProducts(string query="")
    {
        grid.DataSource=repository.GetAll(query).Select(p=>new {
            p.Id,p.Name,p.Category,p.Size,p.Color,p.Condition,p.Price,p.Quantity,
            Type=p.GetProductType()
        }).ToList();
        if(grid.Columns["Type"] is not null) grid.Columns["Type"].Visible=false;
        status.Text=$"Кількість позицій: {grid.Rows.Count}";
    }

    private Clothing ReadForm()
    {
        if(!decimal.TryParse(price.Text,out var p) || p<0) throw new InvalidOperationException("Введіть коректну ціну.");
        if(!int.TryParse(quantity.Text,out var q) || q<0) throw new InvalidOperationException("Введіть коректну кількість.");
        if(string.IsNullOrWhiteSpace(name.Text)) throw new InvalidOperationException("Назва обов'язкова.");
        return new Clothing(name.Text,category.Text,size.Text,color.Text,
            string.IsNullOrWhiteSpace(condition.Text)?"Добрий":condition.Text,p,q,material.Text,season.Text);
    }
    private int SelectedId => grid.CurrentRow is null ? 0 : Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
    private void AddProduct()
    {
        try { repository.Add(ReadForm()); LoadProducts(); status.Text="Товар додано."; }
        catch(Exception ex){MessageBox.Show(ex.Message,"Помилка",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    }
    private void UpdateProduct()
    {
        try { if(SelectedId==0)return; var p=ReadForm(); p.Id=SelectedId; repository.Update(p); LoadProducts(); status.Text="Зміни збережено."; }
        catch(Exception ex){MessageBox.Show(ex.Message,"Помилка",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    }
    private void DeleteProduct()
    {
        if(SelectedId==0)return;
        if(MessageBox.Show("Видалити вибраний товар?","Підтвердження",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        try { repository.Delete(SelectedId); LoadProducts(); status.Text="Товар видалено."; }
        catch(Exception ex){MessageBox.Show(ex.Message,"Помилка",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
    private void FillFields()
    {
        if(grid.CurrentRow is null)return;
        name.Text=Convert.ToString(grid.CurrentRow.Cells["Name"].Value);
        category.Text=Convert.ToString(grid.CurrentRow.Cells["Category"].Value);
        size.Text=Convert.ToString(grid.CurrentRow.Cells["Size"].Value);
        color.Text=Convert.ToString(grid.CurrentRow.Cells["Color"].Value);
        condition.Text=Convert.ToString(grid.CurrentRow.Cells["Condition"].Value);
        price.Text=Convert.ToString(grid.CurrentRow.Cells["Price"].Value);
        quantity.Text=Convert.ToString(grid.CurrentRow.Cells["Quantity"].Value);
    }
}

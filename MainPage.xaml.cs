using CetTodoApp.Data;
using Microsoft.VisualBasic;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
   

    public MainPage()
    {
        InitializeComponent();
        FakeDb.AddToDo("Test1", DateTime.Now.AddDays(-1));
        FakeDb.AddToDo("Test2", DateTime.Now.AddDays(1));
        FakeDb.AddToDo("Test3", DateTime.Now);
        RefreshListView();
    }


    private void AddButton_OnClicked(object? sender, EventArgs e)
    {
       
        if (string.IsNullOrWhiteSpace(Title.Text))
        {
           
            ValidationLabel.IsVisible = true;
            ValidationLabel.Text = "Please enter a title for the task.";
            return; 
        }

       
        if (DueDate.Date < DateTime.Now.Date)
        {
            ValidationLabel.IsVisible = true;
            ValidationLabel.Text = "Due date cannot be in the past.";
            return; 
        }

       
        ValidationLabel.IsVisible = false;
        

      
        FakeDb.AddToDo(Title.Text, DueDate.Date);

        
        Title.Text = string.Empty;
        DueDate.Date = DateTime.Now;

        
        RefreshListView();
    }

    private void RefreshListView()
    {
        TasksListView.ItemsSource = null;
        TasksListView.ItemsSource = FakeDb.Data.Where(x => !x.IsComplete ||
                                                         (x.IsComplete && x.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
    }

    private void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        var item = e.SelectedItem as TodoItem;
        if (item != null)
        {
            FakeDb.ChageCompletionStatus(item);
            RefreshListView();
            // Seçili öğenin vurgulanmasını kaldır (kullanıcı deneyimi için)
            ((ListView)sender).SelectedItem = null;
        }
    }
}
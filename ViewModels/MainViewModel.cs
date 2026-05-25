using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IDialogService _dialogService;
        private readonly PhoneBookContext _context;

        public ObservableCollection<Contact> Contacts { get; set; }

        private string _name = string.Empty;
        private string _phone = string.Empty;
        private Contact _selectedContact;

        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        public Contact SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel(IDialogService dialogService, PhoneBookContext context)
        {
            _dialogService = dialogService ?? throw new System.ArgumentNullException(nameof(dialogService));
            _context = context ?? throw new System.ArgumentNullException(nameof(context));

            // Загрузка контактов из базы данных
            LoadContacts();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void LoadContacts()
        {
            var contactsFromDb = _context.Contacts.ToList();
            Contacts = new ObservableCollection<Contact>(contactsFromDb);
            OnPropertyChanged(nameof(Contacts));
        }

        private void AddContact()
        {
            // Проверка на дубликат в БД
            if (_context.Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером телефона уже существует!");
                return;
            }

            try
            {
                var newContact = new Contact(Name, Phone);
                _context.Contacts.Add(newContact);
                _context.SaveChanges();

                Contacts.Add(newContact);
                Name = string.Empty;
                Phone = string.Empty;
                _dialogService.ShowInfo("Контакт успешно добавлен!");
            }
            catch (System.ArgumentException ex)
            {
                _dialogService.ShowError(ex.Message, "Ошибка ввода");
            }
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);
        }

        private void DeleteContact(Contact contactToDelete)
        {
            if (contactToDelete == null) return;

            bool confirmed = _dialogService.ShowConfirmation(
                $"Вы действительно хотите удалить контакт \"{contactToDelete.Name}\"?",
                "Подтверждение удаления");

            if (!confirmed) return;

            _context.Contacts.Remove(contactToDelete);
            _context.SaveChanges();

            if (Contacts.Contains(contactToDelete))
            {
                Contacts.Remove(contactToDelete);
                if (SelectedContact == contactToDelete)
                {
                    SelectedContact = null;
                }
            }
        }

        private bool CanDeleteContact(Contact contactToDelete)
        {
            return contactToDelete != null;
        }
    }
}
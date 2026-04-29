using System;
using System.Threading.Tasks;
using MediatR;
using Warehouse.Domain.Entities;
using Warehouse.Application.Features.Items.Commands.CreateWarehouseItem;
using Warehouse.Application.Features.Items.Commands.DeleteWarehouseItem;
using Warehouse.Application.Features.Items.Commands.AddStockOperation;
using Warehouse.Application.Features.Items.Commands.DeleteStockOperation;
using Warehouse.Application.Features.Items.Queries.GetAllItems;
using Warehouse.Application.Features.Items.Queries.SearchItemsByName;
using Warehouse.Application.Features.Items.Queries.GetItemsForDisposal;
using Warehouse.Application.Features.Items.Queries.SearchItemsByOperationDate;

namespace Warehouse.Presentation.UI;

public sealed class ConsoleMenu
{
    private readonly IMediator _mediator;
    private readonly ConsoleInputValidator _validator;
    private bool _isRunning = true;

    public ConsoleMenu(IMediator mediator, ConsoleInputValidator validator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task RunAsync()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (_isRunning)
        {
            Console.Clear();
            Console.WriteLine("ГЛАВНОЕ МЕНЮ СКЛАДСКОГО УЧЁТА");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Удалить товар");
            Console.WriteLine("3. Все товары (остатки)");
            Console.WriteLine("4. Поиск по названию");
            Console.WriteLine("5. Поиск по дате операции");
            Console.WriteLine("6. Товары для утилизации");
            Console.WriteLine("7. Операции (поступление/отгрузка/утилизация)");
            Console.WriteLine("0. Выход");
            Console.Write("\nВыбор: ");
            var choice = _validator.ReadMenuChoice(0, 7);
            try { await HandleChoiceAsync(choice); }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nОшибка: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }

    private async Task HandleChoiceAsync(int choice)
    {
        switch (choice)
        {
            case 1: await CreateItemAsync(); break;
            case 2: await DeleteItemAsync(); break;
            case 3: await ShowAllItemsAsync(); break;
            case 4: await SearchByNameAsync(); break;
            case 5: await SearchByDateAsync(); break;
            case 6: await ShowDisposalAsync(); break;
            case 7: await ManageOperationsAsync(); break;
            case 0: _isRunning = false; Console.WriteLine(""); break;
        }
    }

    private async Task CreateItemAsync()
    {
        Console.WriteLine("\nНОВЫЙ ТОВАР");
        var name = _validator.ReadNonEmptyString("Название: ", 200);
        var sku = _validator.ReadNonEmptyString("Артикул: ", 50).ToUpper();
        var unit = _validator.ReadUnitOfMeasure("Ед. изм. (шт/кг/л/м/уп/кор): ");
        var price = _validator.ReadDecimal("Цена: ", 0.01m, 999999.99m);
        var id = await _mediator.Send(new CreateWarehouseItemCommand(name, sku, unit, price));
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Товар создан! ID: {id}");
        Console.ResetColor();
    }

    private async Task DeleteItemAsync()
    {
        Console.WriteLine("\nУДАЛЕНИЕ ТОВАРА");
        var id = _validator.ReadGuid("ID товара: ");
        await _mediator.Send(new DeleteWarehouseItemCommand(id));
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Товар был удалён");
        Console.ResetColor();
    }

    private async Task ShowAllItemsAsync()
    {
        Console.WriteLine("\nТЕКУЩИЕ ОСТАТКИ");
        var items = await _mediator.Send(new GetAllItemsQuery());
        if (items.Count == 0) { Console.WriteLine("Пусто"); return; }
        foreach (var i in items)
            Console.WriteLine($"[{i.Id}] {i.Name} | Арт: {i.Sku} | Ост: {i.CurrentStock} {i.Unit} | Цена: {i.Price:C}");
    }

    private async Task SearchByNameAsync()
    {
        Console.WriteLine("\nПОИСК ПО НАЗВАНИЮ");
        var term = _validator.ReadNonEmptyString("Часть названия: ", 200);
        var items = await _mediator.Send(new SearchItemsByNameQuery(term));
        if (items.Count == 0) { Console.WriteLine("Не найдено"); return; }
        foreach (var i in items)
            Console.WriteLine($"[{i.Id}] {i.Name} | Арт: {i.Sku} | Ост: {i.CurrentStock} {i.Unit}");
    }

    private async Task SearchByDateAsync()
    {
        Console.WriteLine("\nПОИСК ПО ДАТЕ ОПЕРАЦИИ");
        var date = _validator.ReadDate("Дата (дд.мм.гггг): ");
        var items = await _mediator.Send(new SearchItemsByOperationDateQuery(date));
        if (items.Count == 0) { Console.WriteLine("Нет операций на эту дату"); return; }
        foreach (var i in items)
            Console.WriteLine($"[{i.Id}] {i.Name} | Арт: {i.Sku} | Ост: {i.CurrentStock} {i.Unit}");
    }

    private async Task ShowDisposalAsync()
    {
        Console.WriteLine("\nТОВАРЫ ДЛЯ УТИЛИЗАЦИИ");
        var date = _validator.ReadDate("Проверить до даты (дд.мм.гггг): ");
        var items = await _mediator.Send(new GetItemsForDisposalQuery(date));
        if (items.Count == 0) { Console.WriteLine("Всё в порядке!"); return; }
        foreach (var i in items)
            Console.WriteLine($"[{i.Id}] {i.Name} | Утилизировать до: {i.DisposalDate:dd.MM.yyyy} | Ост: {i.CurrentStock}");
    }

    private async Task ManageOperationsAsync()
    {
        Console.WriteLine("\nОПЕРАЦИИ");
        Console.WriteLine("1. Поступление");
        Console.WriteLine("2. Отгрузка");
        Console.WriteLine("3. Утилизация");
        Console.WriteLine("4. Удалить операцию");
        Console.WriteLine("0. Назад");
        var op = _validator.ReadMenuChoice(0, 4);
        if (op == 0) return;

        var itemId = _validator.ReadGuid("ID товара: ");
        var date = _validator.ReadDate("Дата операции (дд.мм.гггг): ");
        var qty = _validator.ReadDecimal("Количество: ", 0.01m, 999999.99m);

        switch (op)
        {
            case 1:
                var noteIn = _validator.ReadOptionalString("Комментарий (Enter - пропустить): ", 100);
                await _mediator.Send(new AddStockOperationCommand(itemId, OperationType.Receipt, date, qty, noteIn, null));
                Console.WriteLine("Принято!"); break;
            case 2:
                var noteOut = _validator.ReadOptionalString("Комментарий (Enter - пропустить): ", 100);
                await _mediator.Send(new AddStockOperationCommand(itemId, OperationType.Shipment, date, qty, noteOut, null));
                Console.WriteLine("Отгружено!"); break;
            case 3:
                var reason = _validator.ReadNonEmptyString("Причина утилизации: ", 200);
                await _mediator.Send(new AddStockOperationCommand(itemId, OperationType.Disposal, date, qty, null, reason));
                Console.WriteLine("Утилизировано!"); break;
            case 4:
                var opId = _validator.ReadGuid("ID операции для удаления: ");
                await _mediator.Send(new DeleteStockOperationCommand(itemId, opId));
                Console.WriteLine("Операция удалена. Остаток пересчитан"); break;
        }
    }
}

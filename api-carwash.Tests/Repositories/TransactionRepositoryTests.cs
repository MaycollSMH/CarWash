using CarWash.Api.Common.Dtos.Transactions;
using CarWash.Api.Repositories;

namespace CarWash.Api.Tests.Repositories;

public class TransactionRepositoryTests : RepositoryTestBase
{
    private WebhookEvent CreateWebhookEvent(string transactionId = "TXN-001") =>
        new()
        {
            TransactionId = transactionId,
            EventType = "payment.success",
            MachineId = "MACHINE-001",
            Signature = "sha256=testsignature",
            RawPayload = "{}"
        };

    private Transaction CreateTransaction(int webhookEventId, string transactionId = "TXN-001") =>
        new()
        {
            AwoaraTransactionId = transactionId,
            MachineId = "MACHINE-001",
            WashProgramId = "PRG-01",
            WashProgramName = "Lavado Completo",
            Amount = 150m,
            TaxAmount = 22.5m,
            TotalAmount = 172.5m,
            Currency = "HNL",
            PaymentMethod = "NFC",
            TransactionDate = DateTime.UtcNow,
            WebhookEventId = webhookEventId,
            Status = "Pending"
        };

    [Fact]
    public async Task AddAsync_PersistsTransaction()
    {
        var evt = CreateWebhookEvent();
        Context.WebhookEvents.Add(evt);
        await Context.SaveChangesAsync();

        var repo = new TransactionRepository(Context);
        var tx = CreateTransaction(evt.Id);

        await repo.AddAsync(tx);

        tx.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetByAwoaraIdAsync_ReturnsCorrectTransaction()
    {
        var evt = CreateWebhookEvent();
        Context.WebhookEvents.Add(evt);
        await Context.SaveChangesAsync();

        var repo = new TransactionRepository(Context);
        await repo.AddAsync(CreateTransaction(evt.Id, "TXN-FIND-001"));

        var found = await repo.GetByAwoaraIdAsync("TXN-FIND-001");

        found.Should().NotBeNull();
        found!.Amount.Should().Be(150m);
        found.TotalAmount.Should().Be(172.5m);
    }

    [Fact]
    public async Task GetByAwoaraIdAsync_ReturnsNull_WhenNotFound()
    {
        var repo = new TransactionRepository(Context);
        var result = await repo.GetByAwoaraIdAsync("DOES-NOT-EXIST");
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByStatus()
    {
        var evt1 = CreateWebhookEvent("TXN-S1");
        var evt2 = new WebhookEvent { TransactionId = "TXN-P1", EventType = "payment.success", MachineId = "M1", Signature = "sig", RawPayload = "{}" };
        Context.WebhookEvents.AddRange(evt1, evt2);
        await Context.SaveChangesAsync();

        var repo = new TransactionRepository(Context);

        var invoiced = CreateTransaction(evt1.Id, "TXN-S1");
        invoiced.Status = "Invoiced";
        await repo.AddAsync(invoiced);

        var pending = CreateTransaction(evt2.Id, "TXN-P1");
        pending.Status = "Pending";
        await repo.AddAsync(pending);

        var (items, total) = await repo.GetPagedAsync(new TransactionFilterDto { Status = "Invoiced" });

        total.Should().Be(1);
        items.Single().AwoaraTransactionId.Should().Be("TXN-S1");
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByMachineId()
    {
        var evt1 = CreateWebhookEvent("TXN-M1");
        var evt2 = new WebhookEvent { TransactionId = "TXN-M2", EventType = "payment.success", MachineId = "MACHINE-002", Signature = "sig", RawPayload = "{}" };
        Context.WebhookEvents.AddRange(evt1, evt2);
        await Context.SaveChangesAsync();

        var repo = new TransactionRepository(Context);

        var tx1 = CreateTransaction(evt1.Id, "TXN-M1");
        tx1.MachineId = "MACHINE-001";
        await repo.AddAsync(tx1);

        var tx2 = new Transaction
        {
            AwoaraTransactionId = "TXN-M2",
            MachineId = "MACHINE-002",
            WashProgramId = "PRG-01",
            WashProgramName = "Basic",
            Amount = 80m,
            TaxAmount = 12m,
            TotalAmount = 92m,
            Currency = "HNL",
            TransactionDate = DateTime.UtcNow,
            WebhookEventId = evt2.Id
        };
        await repo.AddAsync(tx2);

        var (items, total) = await repo.GetPagedAsync(new TransactionFilterDto { MachineId = "MACHINE-001" });

        total.Should().Be(1);
        items.Single().MachineId.Should().Be("MACHINE-001");
    }

    [Fact]
    public async Task UpdateAsync_ChangesStatus()
    {
        var evt = CreateWebhookEvent("TXN-UPD");
        Context.WebhookEvents.Add(evt);
        await Context.SaveChangesAsync();

        var repo = new TransactionRepository(Context);
        var tx = CreateTransaction(evt.Id, "TXN-UPD");
        await repo.AddAsync(tx);

        tx.Status = "Invoiced";
        await repo.UpdateAsync(tx);

        var updated = await repo.GetByAwoaraIdAsync("TXN-UPD");
        updated!.Status.Should().Be("Invoiced");
    }
}

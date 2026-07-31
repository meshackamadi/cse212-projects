using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 1), Item2 (Priority 2), Item3 (Priority 3)
    // Dequeue once.
    // Expected Result: Item3 (highest priority should be removed first)
    // Defect(s) Found:  The Dequeue method had three defects:
    //                  1. The loop stopped one item early (used _queue.Count - 1 instead of _queue.Count)
    //                  2. Used >= instead of > for priority comparison (violated FIFO for equal priorities)
    //                  3. The item was never removed from the queue (missing RemoveAt call)
    //                  After fixing all three defects, the test passes.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 1);
        priorityQueue.Enqueue("Item2", 2);
        priorityQueue.Enqueue("Item3", 3);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("Item3", result, "Highest priority item should be dequeued first.");
        Assert.AreEqual(2, priorityQueue.Length, "Queue should have 2 items remaining.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 1), Item2 (Priority 1), Item3 (Priority 1)
    // Dequeue twice.
    // Expected Result: Item1, then Item2 (FIFO order for same priority)
    // Defect(s) Found:  The >= operator in the priority comparison caused the LAST occurrence
    //                  of the highest priority to be selected instead of the FIRST occurrence.
    //                  Changing to > fixed the FIFO behavior. The RemoveAt bug also needed fixing.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 1);
        priorityQueue.Enqueue("Item2", 1);
        priorityQueue.Enqueue("Item3", 1);

        var result1 = priorityQueue.Dequeue();
        Assert.AreEqual("Item1", result1, "First item with same priority should be dequeued first (FIFO).");

        var result2 = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result2, "Second item with same priority should be dequeued next (FIFO).");

        Assert.AreEqual(1, priorityQueue.Length, "Queue should have 1 item remaining.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 3), Item2 (Priority 1), Item3 (Priority 2)
    // Dequeue once.
    // Expected Result: Item1 (highest priority = 3)
    // Defect(s) Found: No defects found. The algorithm correctly identified the highest priority (3)
    //                  and returned Item1. After fixing the three main bugs, this test passed.
    public void TestPriorityQueue_HighestPriorityFirst()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 3);
        priorityQueue.Enqueue("Item2", 1);
        priorityQueue.Enqueue("Item3", 2);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("Item1", result, "Item with highest priority (3) should be dequeued first.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 2), Item2 (Priority 5), Item3 (Priority 3), Item4 (Priority 5)
    // Dequeue once.
    // Expected Result: Item2 (highest priority = 5, closest to front)
    // Defect(s) Found: The Dequeue method was not removing the item from the queue,
    //                  causing the Length check to fail (queue had 4 items instead of 3).
    //                  Adding RemoveAt(highPriorityIndex) fixed the issue.
    public void TestPriorityQueue_HighestPriorityWithDuplicates_Front()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 2);
        priorityQueue.Enqueue("Item2", 5);
        priorityQueue.Enqueue("Item3", 3);
        priorityQueue.Enqueue("Item4", 5);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result, "Highest priority (5) closest to front should be removed.");
        Assert.AreEqual(3, priorityQueue.Length, "Queue should have 3 items remaining.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 5), Item2 (Priority 3), Item3 (Priority 5), Item4 (Priority 1)
    // Dequeue once.
    // Expected Result: Item1 (highest priority = 5, closest to front)
    // Defect(s) Found: The >= operator caused the algorithm to select Item3 (the last occurrence
    //                  of priority 5) instead of Item1 (the first occurrence).
    //                  Changing to > fixed the FIFO behavior for equal priorities.
    public void TestPriorityQueue_HighestPriorityWithDuplicates_Front2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 5);
        priorityQueue.Enqueue("Item2", 3);
        priorityQueue.Enqueue("Item3", 5);
        priorityQueue.Enqueue("Item4", 1);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("Item1", result, "First occurrence of highest priority (5) should be removed.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 1), Item2 (Priority 2), Item3 (Priority 2), Item4 (Priority 3)
    // Dequeue twice.
    // Expected Result: Item4, then Item2 (Item3 stays in queue)
    // Defect(s) Found: The algorithm was selecting the wrong highest priority item due to
    //                  the loop range error and >= comparison. After fixing both, the
    //                  correct order (Item4 then Item2) was returned.
    public void TestPriorityQueue_MultipleDequeues()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 1);
        priorityQueue.Enqueue("Item2", 2);
        priorityQueue.Enqueue("Item3", 2);
        priorityQueue.Enqueue("Item4", 3);

        var result1 = priorityQueue.Dequeue();
        Assert.AreEqual("Item4", result1, "Highest priority (3) should be removed first.");

        var result2 = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result2, "Next highest priority (2) closest to front should be removed.");

        Assert.AreEqual(2, priorityQueue.Length, "Queue should have 2 items remaining.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 1), Item2 (Priority 2), Item3 (Priority 3), Item4 (Priority 4)
    // Dequeue 3 times.
    // Expected Result: Item4, Item3, Item2 (descending priority order)
    // Defect(s) Found: Found: The loop range error caused the algorithm to skip checking the last item.
    //                  With _queue.Count - 1, the last item (priority 4) was never evaluated.
    //                  Changing to _queue.Count fixed the issue.
    public void TestPriorityQueue_DescendingPriority()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 1);
        priorityQueue.Enqueue("Item2", 2);
        priorityQueue.Enqueue("Item3", 3);
        priorityQueue.Enqueue("Item4", 4);

        var result1 = priorityQueue.Dequeue();
        Assert.AreEqual("Item4", result1, "Highest priority (4) first.");

        var result2 = priorityQueue.Dequeue();
        Assert.AreEqual("Item3", result2, "Next highest priority (3) second.");

        var result3 = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result3, "Next highest priority (2) third.");

        Assert.AreEqual(1, priorityQueue.Length, "Queue should have 1 item remaining.");
    }

    [TestMethod]
    // Scenario: Create a queue with the following items and priorities:
    // Item1 (Priority 1), Item2 (Priority 2), Item3 (Priority 1)
    // Dequeue twice.
    // Expected Result: Item2, then Item1 (Item3 remains in queue)
    // Defect(s) Found: The >= operator caused the algorithm to select Item3 (the last occurrence
    //                  of priority 1) instead of Item1 (the first occurrence) during the second dequeue.
    //                  Changing to > fixed the FIFO behavior.
    public void TestPriorityQueue_NonContiguousOrder()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 1);
        priorityQueue.Enqueue("Item2", 2);
        priorityQueue.Enqueue("Item3", 1);

        var result1 = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result1, "Highest priority (2) first.");

        var result2 = priorityQueue.Dequeue();
        Assert.AreEqual("Item1", result2, "Next highest priority (1) closest to front.");

        Assert.AreEqual(1, priorityQueue.Length, "Queue should have 1 item remaining.");
    }

    [TestMethod]
    // Scenario: Try to dequeue from an empty queue
    // Expected Result: InvalidOperationException with message "The queue is empty."
    // Defect(s) Found: No defects found. The empty queue handling works correctly.
    public void TestPriorityQueue_EmptyQueue()
    {
        var priorityQueue = new PriorityQueue();

        try
        {
            priorityQueue.Dequeue();
            Assert.Fail("Exception should have been thrown when dequeuing from empty queue.");
        }
        catch (InvalidOperationException e)
        {
            Assert.AreEqual("The queue is empty.", e.Message, "Exception message should match.");
        }
        catch (AssertFailedException)
        {
            throw;
        }
        catch (Exception e)
        {
            Assert.Fail($"Unexpected exception of type {e.GetType()} caught: {e.Message}");
        }
    }

    [TestMethod]
    // Scenario: Enqueue 3 items, dequeue 2, then enqueue 1 more, then dequeue 1
    // Expected Result: Correct items in correct order
    // Defect(s) Found: The RemoveAt bug caused items to never be removed from the queue.
    //                  This meant that after dequeuing 2 items, the queue still had 3 items
    //                  instead of 1, causing the test to fail. Adding RemoveAt fixed the issue.
    public void TestPriorityQueue_EnqueueAfterDequeue()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", 1);
        priorityQueue.Enqueue("Item2", 3);
        priorityQueue.Enqueue("Item3", 2);

        var result1 = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result1, "Highest priority (3) first.");

        priorityQueue.Enqueue("Item4", 4);

        var result2 = priorityQueue.Dequeue();
        Assert.AreEqual("Item4", result2, "New highest priority (4) should be removed next.");

        Assert.AreEqual(2, priorityQueue.Length, "Queue should have 2 items remaining.");
    }

    [TestMethod]
    // Scenario: Add items with negative priorities
    // Expected Result: Negative priorities work correctly (higher number = higher priority, even if negative)
    // Defect(s) Found: The RemoveAt bug caused items to never be removed from the queue.
    //                  After fixing RemoveAt, the queue correctly removed the highest priority
    //                  item (-1 is higher than -3 and -5) and reported the correct length.
    public void TestPriorityQueue_NegativePriorities()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Item1", -5);
        priorityQueue.Enqueue("Item2", -1);
        priorityQueue.Enqueue("Item3", -3);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("Item2", result, "Highest priority (-1) should be removed first.");
        Assert.AreEqual(2, priorityQueue.Length, "Queue should have 2 items remaining.");
    }

    [TestMethod]
    // Scenario: Add items with same priority, dequeue all
    // Expected Result: FIFO order maintained
    // Defect(s) Found: The >= operator caused the LAST occurrence of the highest priority
    //                  to be selected first, violating FIFO. After changing to >,
    //                  the items were dequeued in the correct FIFO order: First, Second, Third, Fourth.
    public void TestPriorityQueue_FIFOWithSamePriority()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("First", 1);
        priorityQueue.Enqueue("Second", 1);
        priorityQueue.Enqueue("Third", 1);
        priorityQueue.Enqueue("Fourth", 1);

        var result1 = priorityQueue.Dequeue();
        Assert.AreEqual("First", result1, "FIFO order: First should be first.");

        var result2 = priorityQueue.Dequeue();
        Assert.AreEqual("Second", result2, "FIFO order: Second should be second.");

        var result3 = priorityQueue.Dequeue();
        Assert.AreEqual("Third", result3, "FIFO order: Third should be third.");

        var result4 = priorityQueue.Dequeue();
        Assert.AreEqual("Fourth", result4, "FIFO order: Fourth should be fourth.");

        Assert.AreEqual(0, priorityQueue.Length, "Queue should be empty.");
    }

    // Add more test cases as needed below.
}
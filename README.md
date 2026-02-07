# Sharing Is Caring - Exercises

## Instructions

Your goal is to make all tests pass by finding the correct paths through the
state machine.

Replace all `"????"` placeholders with the correct status codes.

### Available Status Codes

```
CR01, VL02, RJ03, AP04, PK05, HD06, CA07, IT08, OD09, DL10, LO11, RF12, RT13, FD14
```

### How to Run Tests

```bash
cd sharing-is-caring
dotnet test tests/sharing-is-caring.Exercises
```

### Exercises

| # | Name         | Difficulty | Description                                             |
|---|--------------|------------|---------------------------------------------------------|
| 1 | Happy Path   | ⭐ Easy     | Find the shortest route to DL10                         |
| 2 | Lost & Found | ⭐⭐ Medium  | Shipment gets lost (LO11), found (FD14), then delivered |
| 3 | Long Way     | ⭐⭐⭐ Hard   | Visit at least 8 different states before DL10           |

### Tips

- **Terminal states** - DL10 (Delivered) and RF12 (Refunded) are final states
- **Invalid transitions return false** - If `M()` returns false, the transition
  is not allowed
- **Try different combinations** - Use trial and error to discover valid
  transitions

Good luck!


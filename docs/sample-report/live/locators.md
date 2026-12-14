# Element locators

Target: samples/PracticeApp/bin/Release/net10.0-windows/PracticeApp.exe

70 elements: 25 have an AutomationId, 45 need one for a stable locator.

FlaUI locators start from the screen's window (`window`); Appium locators from the session (`driver`, Windows / NovaWindows driver). Use the Strength column to pick: high is best, low breaks easily. Every locator listed finds exactly one element on its window.

The same data is in `locators.json` (for generating page objects) and `locators.csv` (for spreadsheets).

## Screen: OrdersWindow

| Element | AutomationId | Name | Control | Strength | Note | FlaUI locator | Appium locator |
|---|---|---|---|---|---|---|---|
| MenuBar "System" #SystemMenuBar | SystemMenuBar | System | MenuBar | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SystemMenuBar"))` | `driver.FindElement(MobileBy.AccessibilityId("SystemMenuBar"))` |
| MenuItem "System" | - | System | MenuItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SystemMenuBar")).FindFirstDescendant(cf => cf.ByName("System").And(cf.ByControlType(ControlType.MenuItem)))` | `driver.FindElement(MobileBy.AccessibilityId("SystemMenuBar")).FindElement(By.XPath(".//MenuItem[@Name='System']"))` |
| Button "Minimize" #Minimize-Restore | Minimize-Restore | Minimize | Button | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("Minimize-Restore"))` | `driver.FindElement(MobileBy.AccessibilityId("Minimize-Restore"))` |
| Button "Maximize" #Maximize-Restore | Maximize-Restore | Maximize | Button | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("Maximize-Restore"))` | `driver.FindElement(MobileBy.AccessibilityId("Maximize-Restore"))` |
| Button "Close" #Close | Close | Close | Button | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("Close"))` | `driver.FindElement(MobileBy.AccessibilityId("Close"))` |
| MenuItem "File" #FileMenu | FileMenu | File | MenuItem | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("FileMenu"))` | `driver.FindElement(MobileBy.AccessibilityId("FileMenu"))` |
| Text "_File" | - | _File | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("FileMenu")).FindFirstDescendant(cf => cf.ByName("_File").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("FileMenu")).FindElement(By.XPath(".//Text[@Name='_File']"))` |
| Text "Search:" | - | Search: | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByName("Search:").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Search:']"))` |
| Text "_Search:" | - | _Search: | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByName("_Search:").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='_Search:']"))` |
| Edit #SearchBox | SearchBox | - | Edit | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SearchBox"))` | `driver.FindElement(MobileBy.AccessibilityId("SearchBox"))` |
| Button "Search" #SearchButton | SearchButton | Search | Button | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SearchButton"))` | `driver.FindElement(MobileBy.AccessibilityId("SearchButton"))` |
| Button "Clear" #Button_1 | Button_1 | Clear | Button | medium | Generated-looking ID, may change | `window.FindFirstDescendant(cf => cf.ByName("Clear").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Clear']"))` |
| Button | - | - | Button | low | Add an AutomationId | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[5]` | `driver.FindElement(By.XPath("(//Button)[6]"))` |
| ComboBox | - | - | ComboBox | low | Add an AutomationId | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.ComboBox))[0]` | `driver.FindElement(By.XPath("(//ComboBox)[1]"))` |
| CheckBox "Only my orders" #OnlyMineCheckBox | OnlyMineCheckBox | Only my orders | CheckBox | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("OnlyMineCheckBox"))` | `driver.FindElement(MobileBy.AccessibilityId("OnlyMineCheckBox"))` |
| Button "Delete" #ActionButton | ActionButton | Delete | Button | medium | ID is used more than once, give it a unique one | `window.FindFirstDescendant(cf => cf.ByName("Delete").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Delete']"))` |
| Button "Export" #ActionButton | ActionButton | Export | Button | medium | ID is used more than once, give it a unique one | `window.FindFirstDescendant(cf => cf.ByName("Export").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Export']"))` |
| Button "Save" #SaveButton | SaveButton | Save | Button | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SaveButton"))` | `driver.FindElement(MobileBy.AccessibilityId("SaveButton"))` |
| List "Recent orders" #OrdersList | OrdersList | Recent orders | List | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList"))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList"))` |
| ListItem "Order { OrderNumber = SO-1001, Customer = Contoso }" | - | Order { OrderNumber = SO-1001, Customer = Contoso } | ListItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1001, Customer = Contoso }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1001, Customer = Contoso }']"))` |
| Button "Remove" #RemoveButton | RemoveButton | Remove | Button | low | ID is used more than once, give it a unique one | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[9]` | `driver.FindElement(By.XPath("(//Button)[10]"))` |
| Text "SO-1001" | - | SO-1001 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1001']"))` |
| ListItem "Order { OrderNumber = SO-1002, Customer = Fabrikam }" | - | Order { OrderNumber = SO-1002, Customer = Fabrikam } | ListItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1002, Customer = Fabrikam }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1002, Customer = Fabrikam }']"))` |
| Button "Remove" #RemoveButton | RemoveButton | Remove | Button | low | ID is used more than once, give it a unique one | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[10]` | `driver.FindElement(By.XPath("(//Button)[11]"))` |
| Text "SO-1002" | - | SO-1002 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1002']"))` |
| ListItem "Order { OrderNumber = SO-1003, Customer = Northwind }" | - | Order { OrderNumber = SO-1003, Customer = Northwind } | ListItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1003, Customer = Northwind }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1003, Customer = Northwind }']"))` |
| Button "Remove" #RemoveButton | RemoveButton | Remove | Button | low | ID is used more than once, give it a unique one | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[11]` | `driver.FindElement(By.XPath("(//Button)[12]"))` |
| Text "SO-1003" | - | SO-1003 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1003']"))` |
| ListItem "Order { OrderNumber = SO-1004, Customer = Adventure Works }" | - | Order { OrderNumber = SO-1004, Customer = Adventure Works } | ListItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1004, Customer = Adventure Works }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1004, Customer = Adventure Works }']"))` |
| Button "Remove" #RemoveButton | RemoveButton | Remove | Button | low | ID is used more than once, give it a unique one | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[12]` | `driver.FindElement(By.XPath("(//Button)[13]"))` |
| Text "SO-1004" | - | SO-1004 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1004']"))` |
| Tab #OrderTabs | OrderTabs | - | Tab | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrderTabs"))` | `driver.FindElement(MobileBy.AccessibilityId("OrderTabs"))` |
| TabItem "Lines" #LinesTab | LinesTab | Lines | TabItem | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("LinesTab"))` | `driver.FindElement(MobileBy.AccessibilityId("LinesTab"))` |
| Text "Lines" | - | Lines | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("LinesTab")).FindFirstDescendant(cf => cf.ByName("Lines").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("LinesTab")).FindElement(By.XPath(".//Text[@Name='Lines']"))` |
| DataGrid "Order lines" #OrdersGrid | OrdersGrid | Order lines | DataGrid | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersGrid"))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersGrid"))` |
| Header #PART_ColumnHeadersPresenter | PART_ColumnHeadersPresenter | - | Header | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter"))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter"))` |
| HeaderItem "Order" | - | Order | HeaderItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Order").And(cf.ByControlType(ControlType.HeaderItem)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//HeaderItem[@Name='Order']"))` |
| Text "Order" | - | Order | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Order").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//Text[@Name='Order']"))` |
| HeaderItem "Customer" | - | Customer | HeaderItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Customer").And(cf.ByControlType(ControlType.HeaderItem)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//HeaderItem[@Name='Customer']"))` |
| Text "Customer" | - | Customer | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Customer").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//Text[@Name='Customer']"))` |
| DataItem "Order { OrderNumber = SO-1001, Customer = Contoso }" #SO-1001 | SO-1001 | Order { OrderNumber = SO-1001, Customer = Contoso } | DataItem | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001"))` |
| Custom(DataGridCell) "SO-1001" | - | SO-1001 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Custom[@Name='SO-1001']"))` |
| Text "SO-1001" | - | SO-1001 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Text[@Name='SO-1001']"))` |
| Custom(DataGridCell) "Contoso" | - | Contoso | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("Contoso").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Custom[@Name='Contoso']"))` |
| Text "Contoso" | - | Contoso | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("Contoso").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Text[@Name='Contoso']"))` |
| Custom(DataGridCell) "Item: Order { OrderNumber = SO-1001, Customer = Contoso }, …" | - | Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2']"))` |
| Button "View" | - | View | Button | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| DataItem "Order { OrderNumber = SO-1002, Customer = Fabrikam }" #SO-1002 | SO-1002 | Order { OrderNumber = SO-1002, Customer = Fabrikam } | DataItem | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002"))` |
| Custom(DataGridCell) "SO-1002" | - | SO-1002 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Custom[@Name='SO-1002']"))` |
| Text "SO-1002" | - | SO-1002 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Text[@Name='SO-1002']"))` |
| Custom(DataGridCell) "Fabrikam" | - | Fabrikam | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("Fabrikam").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Custom[@Name='Fabrikam']"))` |
| Text "Fabrikam" | - | Fabrikam | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("Fabrikam").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Text[@Name='Fabrikam']"))` |
| Custom(DataGridCell) "Item: Order { OrderNumber = SO-1002, Customer = Fabrikam },…" | - | Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2']"))` |
| Button "View" | - | View | Button | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| DataItem "Order { OrderNumber = SO-1003, Customer = Northwind }" #SO-1003 | SO-1003 | Order { OrderNumber = SO-1003, Customer = Northwind } | DataItem | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003"))` |
| Custom(DataGridCell) "SO-1003" | - | SO-1003 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Custom[@Name='SO-1003']"))` |
| Text "SO-1003" | - | SO-1003 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Text[@Name='SO-1003']"))` |
| Custom(DataGridCell) "Northwind" | - | Northwind | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("Northwind").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Custom[@Name='Northwind']"))` |
| Text "Northwind" | - | Northwind | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("Northwind").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Text[@Name='Northwind']"))` |
| Custom(DataGridCell) "Item: Order { OrderNumber = SO-1003, Customer = Northwind }…" | - | Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2']"))` |
| Button "View" | - | View | Button | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| DataItem "Order { OrderNumber = SO-1004, Customer = Adventure Works }" #SO-1004 | SO-1004 | Order { OrderNumber = SO-1004, Customer = Adventure Works } | DataItem | high |  | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004"))` |
| Custom(DataGridCell) "SO-1004" | - | SO-1004 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Custom[@Name='SO-1004']"))` |
| Text "SO-1004" | - | SO-1004 | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Text[@Name='SO-1004']"))` |
| Custom(DataGridCell) "Adventure Works" | - | Adventure Works | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("Adventure Works").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Custom[@Name='Adventure Works']"))` |
| Text "Adventure Works" | - | Adventure Works | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("Adventure Works").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Text[@Name='Adventure Works']"))` |
| Custom(DataGridCell) "Item: Order { OrderNumber = SO-1004, Customer = Adventure W…" | - | Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2 | Custom | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2']"))` |
| Button "View" | - | View | Button | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| TabItem "Details" | - | Details | TabItem | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrderTabs")).FindFirstDescendant(cf => cf.ByName("Details").And(cf.ByControlType(ControlType.TabItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrderTabs")).FindElement(By.XPath(".//TabItem[@Name='Details']"))` |
| Text "Details" | - | Details | Text | medium | Add an AutomationId | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrderTabs")).FindFirstDescendant(cf => cf.ByName("Details").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrderTabs")).FindElement(By.XPath(".//Text[@Name='Details']"))` |

### Backup locators

Other locators that also find exactly one element, for when the first one stops working.

**MenuBar "System" #SystemMenuBar**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SystemMenuBar" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SystemMenuBar"))` | `driver.FindElement(MobileBy.AccessibilityId("SystemMenuBar"))` |
| 2 | medium | Name="System" + ControlType=MenuBar (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("System").And(cf.ByControlType(ControlType.MenuBar)))` | `driver.FindElement(By.XPath("//MenuBar[@Name='System']"))` |
| 3 | low | ControlType=MenuBar, match #1 (window "OrdersWindow") | The 1st MenuBar on the window. Breaks as soon as a MenuBar is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.MenuBar))[0]` | `driver.FindElement(By.XPath("(//MenuBar)[1]"))` |

**MenuItem "System"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SystemMenuBar": Name="System" + ControlType=MenuItem (window "OrdersWindow") | Looks inside "SystemMenuBar" (MenuBar) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SystemMenuBar")).FindFirstDescendant(cf => cf.ByName("System").And(cf.ByControlType(ControlType.MenuItem)))` | `driver.FindElement(MobileBy.AccessibilityId("SystemMenuBar")).FindElement(By.XPath(".//MenuItem[@Name='System']"))` |
| 2 | medium | Name="System" + ControlType=MenuItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("System").And(cf.ByControlType(ControlType.MenuItem)))` | `driver.FindElement(By.XPath("//MenuItem[@Name='System']"))` |
| 3 | low | ControlType=MenuItem, match #1 (window "OrdersWindow") | The 1st MenuItem on the window. Breaks as soon as a MenuItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.MenuItem))[0]` | `driver.FindElement(By.XPath("(//MenuItem)[1]"))` |

**Button "Minimize" #Minimize-Restore**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="Minimize-Restore" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("Minimize-Restore"))` | `driver.FindElement(MobileBy.AccessibilityId("Minimize-Restore"))` |
| 2 | medium | Name="Minimize" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Minimize").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Minimize']"))` |
| 3 | low | ControlType=Button, match #1 (window "OrdersWindow") | The 1st Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[0]` | `driver.FindElement(By.XPath("(//Button)[1]"))` |

**Button "Maximize" #Maximize-Restore**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="Maximize-Restore" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("Maximize-Restore"))` | `driver.FindElement(MobileBy.AccessibilityId("Maximize-Restore"))` |
| 2 | medium | Name="Maximize" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Maximize").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Maximize']"))` |
| 3 | low | ControlType=Button, match #2 (window "OrdersWindow") | The 2nd Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[1]` | `driver.FindElement(By.XPath("(//Button)[2]"))` |

**Button "Close" #Close**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="Close" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("Close"))` | `driver.FindElement(MobileBy.AccessibilityId("Close"))` |
| 2 | medium | Name="Close" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Close").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Close']"))` |
| 3 | low | ControlType=Button, match #3 (window "OrdersWindow") | The 3rd Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[2]` | `driver.FindElement(By.XPath("(//Button)[3]"))` |

**MenuItem "File" #FileMenu**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="FileMenu" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("FileMenu"))` | `driver.FindElement(MobileBy.AccessibilityId("FileMenu"))` |
| 2 | medium | Name="File" + ControlType=MenuItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("File").And(cf.ByControlType(ControlType.MenuItem)))` | `driver.FindElement(By.XPath("//MenuItem[@Name='File']"))` |
| 3 | low | ControlType=MenuItem, match #2 (window "OrdersWindow") | The 2nd MenuItem on the window. Breaks as soon as a MenuItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.MenuItem))[1]` | `driver.FindElement(By.XPath("(//MenuItem)[2]"))` |

**Text "_File"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "FileMenu": Name="_File" + ControlType=Text (window "OrdersWindow") | Looks inside "FileMenu" (MenuItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("FileMenu")).FindFirstDescendant(cf => cf.ByName("_File").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("FileMenu")).FindElement(By.XPath(".//Text[@Name='_File']"))` |
| 2 | medium | Name="_File" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("_File").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='_File']"))` |
| 3 | low | ControlType=Text, match #1 (window "OrdersWindow") | The 1st Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[0]` | `driver.FindElement(By.XPath("(//Text)[1]"))` |

**Text "Search:"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | Name="Search:" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Search:").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Search:']"))` |
| 2 | low | ControlType=Text, match #2 (window "OrdersWindow") | The 2nd Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[1]` | `driver.FindElement(By.XPath("(//Text)[2]"))` |

**Text "_Search:"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | Name="_Search:" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("_Search:").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='_Search:']"))` |
| 2 | low | ControlType=Text, match #3 (window "OrdersWindow") | The 3rd Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[2]` | `driver.FindElement(By.XPath("(//Text)[3]"))` |

**Edit #SearchBox**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SearchBox" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SearchBox"))` | `driver.FindElement(MobileBy.AccessibilityId("SearchBox"))` |
| 2 | low | ControlType=Edit, match #1 (window "OrdersWindow") | The 1st Edit on the window. Breaks as soon as a Edit is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Edit))[0]` | `driver.FindElement(By.XPath("(//Edit)[1]"))` |

**Button "Search" #SearchButton**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SearchButton" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SearchButton"))` | `driver.FindElement(MobileBy.AccessibilityId("SearchButton"))` |
| 2 | medium | Name="Search" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Search").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Search']"))` |
| 3 | low | ControlType=Button, match #4 (window "OrdersWindow") | The 4th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[3]` | `driver.FindElement(By.XPath("(//Button)[4]"))` |

**Button "Clear" #Button_1**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | Name="Clear" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Clear").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Clear']"))` |
| 2 | low | AutomationId="Button_1" (window "OrdersWindow") | Unique now, but "Button_1" looks machine-made (for example generated by a translation tool), so it may change in the next build. | `window.FindFirstDescendant(cf => cf.ByAutomationId("Button_1"))` | `driver.FindElement(MobileBy.AccessibilityId("Button_1"))` |
| 3 | low | ControlType=Button, match #5 (window "OrdersWindow") | The 5th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[4]` | `driver.FindElement(By.XPath("(//Button)[5]"))` |

**CheckBox "Only my orders" #OnlyMineCheckBox**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="OnlyMineCheckBox" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OnlyMineCheckBox"))` | `driver.FindElement(MobileBy.AccessibilityId("OnlyMineCheckBox"))` |
| 2 | medium | Name="Only my orders" + ControlType=CheckBox (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Only my orders").And(cf.ByControlType(ControlType.CheckBox)))` | `driver.FindElement(By.XPath("//CheckBox[@Name='Only my orders']"))` |
| 3 | low | ControlType=CheckBox, match #1 (window "OrdersWindow") | The 1st CheckBox on the window. Breaks as soon as a CheckBox is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.CheckBox))[0]` | `driver.FindElement(By.XPath("(//CheckBox)[1]"))` |

**Button "Delete" #ActionButton**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | Name="Delete" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Delete").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Delete']"))` |
| 2 | low | ControlType=Button, match #7 (window "OrdersWindow") | The 7th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[6]` | `driver.FindElement(By.XPath("(//Button)[7]"))` |

**Button "Export" #ActionButton**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | Name="Export" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Export").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Export']"))` |
| 2 | low | ControlType=Button, match #8 (window "OrdersWindow") | The 8th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[7]` | `driver.FindElement(By.XPath("(//Button)[8]"))` |

**Button "Save" #SaveButton**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SaveButton" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SaveButton"))` | `driver.FindElement(MobileBy.AccessibilityId("SaveButton"))` |
| 2 | medium | Name="Save" + ControlType=Button (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Save").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(By.XPath("//Button[@Name='Save']"))` |
| 3 | low | ControlType=Button, match #9 (window "OrdersWindow") | The 9th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[8]` | `driver.FindElement(By.XPath("(//Button)[9]"))` |

**List "Recent orders" #OrdersList**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="OrdersList" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList"))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList"))` |
| 2 | medium | Name="Recent orders" + ControlType=List (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Recent orders").And(cf.ByControlType(ControlType.List)))` | `driver.FindElement(By.XPath("//List[@Name='Recent orders']"))` |
| 3 | low | ControlType=List, match #1 (window "OrdersWindow") | The 1st List on the window. Breaks as soon as a List is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.List))[0]` | `driver.FindElement(By.XPath("(//List)[1]"))` |

**ListItem "Order { OrderNumber = SO-1001, Customer = Contoso }"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="Order { OrderNumber = SO-1001, Customer = Contoso }" + ControlType=ListItem (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1001, Customer = Contoso }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1001, Customer = Contoso }']"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1001, Customer = Contoso }" + ControlType=ListItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1001, Customer = Contoso }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(By.XPath("//ListItem[@Name='Order { OrderNumber = SO-1001, Customer = Contoso }']"))` |
| 3 | low | ControlType=ListItem, match #1 (window "OrdersWindow") | The 1st ListItem on the window. Breaks as soon as a ListItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem))[0]` | `driver.FindElement(By.XPath("(//ListItem)[1]"))` |

**Text "SO-1001"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="SO-1001" + ControlType=Text (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1001']"))` |
| 2 | low | ControlType=Text, match #11 (window "OrdersWindow") | The 11th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[10]` | `driver.FindElement(By.XPath("(//Text)[11]"))` |

**ListItem "Order { OrderNumber = SO-1002, Customer = Fabrikam }"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="Order { OrderNumber = SO-1002, Customer = Fabrikam }" + ControlType=ListItem (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1002, Customer = Fabrikam }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1002, Customer = Fabrikam }']"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1002, Customer = Fabrikam }" + ControlType=ListItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1002, Customer = Fabrikam }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(By.XPath("//ListItem[@Name='Order { OrderNumber = SO-1002, Customer = Fabrikam }']"))` |
| 3 | low | ControlType=ListItem, match #2 (window "OrdersWindow") | The 2nd ListItem on the window. Breaks as soon as a ListItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem))[1]` | `driver.FindElement(By.XPath("(//ListItem)[2]"))` |

**Text "SO-1002"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="SO-1002" + ControlType=Text (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1002']"))` |
| 2 | low | ControlType=Text, match #13 (window "OrdersWindow") | The 13th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[12]` | `driver.FindElement(By.XPath("(//Text)[13]"))` |

**ListItem "Order { OrderNumber = SO-1003, Customer = Northwind }"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="Order { OrderNumber = SO-1003, Customer = Northwind }" + ControlType=ListItem (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1003, Customer = Northwind }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1003, Customer = Northwind }']"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1003, Customer = Northwind }" + ControlType=ListItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1003, Customer = Northwind }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(By.XPath("//ListItem[@Name='Order { OrderNumber = SO-1003, Customer = Northwind }']"))` |
| 3 | low | ControlType=ListItem, match #3 (window "OrdersWindow") | The 3rd ListItem on the window. Breaks as soon as a ListItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem))[2]` | `driver.FindElement(By.XPath("(//ListItem)[3]"))` |

**Text "SO-1003"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="SO-1003" + ControlType=Text (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1003']"))` |
| 2 | low | ControlType=Text, match #15 (window "OrdersWindow") | The 15th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[14]` | `driver.FindElement(By.XPath("(//Text)[15]"))` |

**ListItem "Order { OrderNumber = SO-1004, Customer = Adventure Works }"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="Order { OrderNumber = SO-1004, Customer = Adventure Works }" + ControlType=ListItem (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1004, Customer = Adventure Works }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//ListItem[@Name='Order { OrderNumber = SO-1004, Customer = Adventure Works }']"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1004, Customer = Adventure Works }" + ControlType=ListItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1004, Customer = Adventure Works }").And(cf.ByControlType(ControlType.ListItem)))` | `driver.FindElement(By.XPath("//ListItem[@Name='Order { OrderNumber = SO-1004, Customer = Adventure Works }']"))` |
| 3 | low | ControlType=ListItem, match #4 (window "OrdersWindow") | The 4th ListItem on the window. Breaks as soon as a ListItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem))[3]` | `driver.FindElement(By.XPath("(//ListItem)[4]"))` |

**Text "SO-1004"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrdersList": Name="SO-1004" + ControlType=Text (window "OrdersWindow") | Looks inside "OrdersList" (List) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersList")).FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersList")).FindElement(By.XPath(".//Text[@Name='SO-1004']"))` |
| 2 | low | ControlType=Text, match #17 (window "OrdersWindow") | The 17th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[16]` | `driver.FindElement(By.XPath("(//Text)[17]"))` |

**Tab #OrderTabs**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="OrderTabs" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrderTabs"))` | `driver.FindElement(MobileBy.AccessibilityId("OrderTabs"))` |
| 2 | low | ControlType=Tab, match #1 (window "OrdersWindow") | The 1st Tab on the window. Breaks as soon as a Tab is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Tab))[0]` | `driver.FindElement(By.XPath("(//Tab)[1]"))` |

**TabItem "Lines" #LinesTab**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="LinesTab" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("LinesTab"))` | `driver.FindElement(MobileBy.AccessibilityId("LinesTab"))` |
| 2 | medium | Name="Lines" + ControlType=TabItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Lines").And(cf.ByControlType(ControlType.TabItem)))` | `driver.FindElement(By.XPath("//TabItem[@Name='Lines']"))` |
| 3 | low | ControlType=TabItem, match #1 (window "OrdersWindow") | The 1st TabItem on the window. Breaks as soon as a TabItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.TabItem))[0]` | `driver.FindElement(By.XPath("(//TabItem)[1]"))` |

**Text "Lines"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "LinesTab": Name="Lines" + ControlType=Text (window "OrdersWindow") | Looks inside "LinesTab" (TabItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("LinesTab")).FindFirstDescendant(cf => cf.ByName("Lines").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("LinesTab")).FindElement(By.XPath(".//Text[@Name='Lines']"))` |
| 2 | medium | Name="Lines" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Lines").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Lines']"))` |
| 3 | low | ControlType=Text, match #18 (window "OrdersWindow") | The 18th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[17]` | `driver.FindElement(By.XPath("(//Text)[18]"))` |

**DataGrid "Order lines" #OrdersGrid**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="OrdersGrid" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrdersGrid"))` | `driver.FindElement(MobileBy.AccessibilityId("OrdersGrid"))` |
| 2 | medium | Name="Order lines" + ControlType=DataGrid (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order lines").And(cf.ByControlType(ControlType.DataGrid)))` | `driver.FindElement(By.XPath("//DataGrid[@Name='Order lines']"))` |
| 3 | low | ControlType=DataGrid, match #1 (window "OrdersWindow") | The 1st DataGrid on the window. Breaks as soon as a DataGrid is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.DataGrid))[0]` | `driver.FindElement(By.XPath("(//DataGrid)[1]"))` |

**Header #PART_ColumnHeadersPresenter**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="PART_ColumnHeadersPresenter" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter"))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter"))` |
| 2 | low | ControlType=Header, match #1 (window "OrdersWindow") | The 1st Header on the window. Breaks as soon as a Header is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Header))[0]` | `driver.FindElement(By.XPath("(//Header)[1]"))` |

**HeaderItem "Order"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "PART_ColumnHeadersPresenter": Name="Order" + ControlType=HeaderItem (window "OrdersWindow") | Looks inside "PART_ColumnHeadersPresenter" (Header) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Order").And(cf.ByControlType(ControlType.HeaderItem)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//HeaderItem[@Name='Order']"))` |
| 2 | medium | Name="Order" + ControlType=HeaderItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order").And(cf.ByControlType(ControlType.HeaderItem)))` | `driver.FindElement(By.XPath("//HeaderItem[@Name='Order']"))` |
| 3 | low | ControlType=HeaderItem, match #1 (window "OrdersWindow") | The 1st HeaderItem on the window. Breaks as soon as a HeaderItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.HeaderItem))[0]` | `driver.FindElement(By.XPath("(//HeaderItem)[1]"))` |

**Text "Order"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "PART_ColumnHeadersPresenter": Name="Order" + ControlType=Text (window "OrdersWindow") | Looks inside "PART_ColumnHeadersPresenter" (Header) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Order").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//Text[@Name='Order']"))` |
| 2 | medium | Name="Order" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Order']"))` |
| 3 | low | ControlType=Text, match #19 (window "OrdersWindow") | The 19th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[18]` | `driver.FindElement(By.XPath("(//Text)[19]"))` |

**HeaderItem "Customer"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "PART_ColumnHeadersPresenter": Name="Customer" + ControlType=HeaderItem (window "OrdersWindow") | Looks inside "PART_ColumnHeadersPresenter" (Header) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Customer").And(cf.ByControlType(ControlType.HeaderItem)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//HeaderItem[@Name='Customer']"))` |
| 2 | medium | Name="Customer" + ControlType=HeaderItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Customer").And(cf.ByControlType(ControlType.HeaderItem)))` | `driver.FindElement(By.XPath("//HeaderItem[@Name='Customer']"))` |
| 3 | low | ControlType=HeaderItem, match #2 (window "OrdersWindow") | The 2nd HeaderItem on the window. Breaks as soon as a HeaderItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.HeaderItem))[1]` | `driver.FindElement(By.XPath("(//HeaderItem)[2]"))` |

**Text "Customer"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "PART_ColumnHeadersPresenter": Name="Customer" + ControlType=Text (window "OrdersWindow") | Looks inside "PART_ColumnHeadersPresenter" (Header) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("PART_ColumnHeadersPresenter")).FindFirstDescendant(cf => cf.ByName("Customer").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("PART_ColumnHeadersPresenter")).FindElement(By.XPath(".//Text[@Name='Customer']"))` |
| 2 | medium | Name="Customer" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Customer").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Customer']"))` |
| 3 | low | ControlType=Text, match #20 (window "OrdersWindow") | The 20th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[19]` | `driver.FindElement(By.XPath("(//Text)[20]"))` |

**DataItem "Order { OrderNumber = SO-1001, Customer = Contoso }" #SO-1001**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SO-1001" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1001, Customer = Contoso }" + ControlType=DataItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1001, Customer = Contoso }").And(cf.ByControlType(ControlType.DataItem)))` | `driver.FindElement(By.XPath("//DataItem[@Name='Order { OrderNumber = SO-1001, Customer = Contoso }']"))` |
| 3 | low | ControlType=DataItem, match #1 (window "OrdersWindow") | The 1st DataItem on the window. Breaks as soon as a DataItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.DataItem))[0]` | `driver.FindElement(By.XPath("(//DataItem)[1]"))` |

**Custom(DataGridCell) "SO-1001"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1001": Name="SO-1001" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1001" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Custom[@Name='SO-1001']"))` |
| 2 | medium | Name="SO-1001" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='SO-1001']"))` |
| 3 | low | ControlType=Custom, match #1 (window "OrdersWindow") | The 1st Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[0]` | `driver.FindElement(By.XPath("(//Custom)[1]"))` |

**Text "SO-1001"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1001": Name="SO-1001" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1001" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("SO-1001").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Text[@Name='SO-1001']"))` |
| 2 | low | ControlType=Text, match #22 (window "OrdersWindow") | The 22nd Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[21]` | `driver.FindElement(By.XPath("(//Text)[22]"))` |

**Custom(DataGridCell) "Contoso"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1001": Name="Contoso" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1001" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("Contoso").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Custom[@Name='Contoso']"))` |
| 2 | medium | Name="Contoso" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Contoso").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Contoso']"))` |
| 3 | low | ControlType=Custom, match #2 (window "OrdersWindow") | The 2nd Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[1]` | `driver.FindElement(By.XPath("(//Custom)[2]"))` |

**Text "Contoso"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1001": Name="Contoso" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1001" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("Contoso").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Text[@Name='Contoso']"))` |
| 2 | medium | Name="Contoso" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Contoso").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Contoso']"))` |
| 3 | low | ControlType=Text, match #23 (window "OrdersWindow") | The 23rd Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[22]` | `driver.FindElement(By.XPath("(//Text)[23]"))` |

**Custom(DataGridCell) "Item: Order { OrderNumber = SO-1001, Customer = Contoso }, …"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1001": Name="Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1001" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2']"))` |
| 2 | medium | Name="Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Item: Order { OrderNumber = SO-1001, Customer = Contoso }, Column Display Index: 2']"))` |
| 3 | low | ControlType=Custom, match #3 (window "OrdersWindow") | The 3rd Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[2]` | `driver.FindElement(By.XPath("(//Custom)[3]"))` |

**Button "View"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1001": Name="View" + ControlType=Button (window "OrdersWindow") | Looks inside "SO-1001" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1001")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1001")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| 2 | low | ControlType=Button, match #14 (window "OrdersWindow") | The 14th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[13]` | `driver.FindElement(By.XPath("(//Button)[14]"))` |

**DataItem "Order { OrderNumber = SO-1002, Customer = Fabrikam }" #SO-1002**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SO-1002" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1002, Customer = Fabrikam }" + ControlType=DataItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1002, Customer = Fabrikam }").And(cf.ByControlType(ControlType.DataItem)))` | `driver.FindElement(By.XPath("//DataItem[@Name='Order { OrderNumber = SO-1002, Customer = Fabrikam }']"))` |
| 3 | low | ControlType=DataItem, match #2 (window "OrdersWindow") | The 2nd DataItem on the window. Breaks as soon as a DataItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.DataItem))[1]` | `driver.FindElement(By.XPath("(//DataItem)[2]"))` |

**Custom(DataGridCell) "SO-1002"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1002": Name="SO-1002" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1002" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Custom[@Name='SO-1002']"))` |
| 2 | medium | Name="SO-1002" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='SO-1002']"))` |
| 3 | low | ControlType=Custom, match #4 (window "OrdersWindow") | The 4th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[3]` | `driver.FindElement(By.XPath("(//Custom)[4]"))` |

**Text "SO-1002"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1002": Name="SO-1002" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1002" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("SO-1002").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Text[@Name='SO-1002']"))` |
| 2 | low | ControlType=Text, match #25 (window "OrdersWindow") | The 25th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[24]` | `driver.FindElement(By.XPath("(//Text)[25]"))` |

**Custom(DataGridCell) "Fabrikam"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1002": Name="Fabrikam" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1002" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("Fabrikam").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Custom[@Name='Fabrikam']"))` |
| 2 | medium | Name="Fabrikam" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Fabrikam").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Fabrikam']"))` |
| 3 | low | ControlType=Custom, match #5 (window "OrdersWindow") | The 5th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[4]` | `driver.FindElement(By.XPath("(//Custom)[5]"))` |

**Text "Fabrikam"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1002": Name="Fabrikam" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1002" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("Fabrikam").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Text[@Name='Fabrikam']"))` |
| 2 | medium | Name="Fabrikam" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Fabrikam").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Fabrikam']"))` |
| 3 | low | ControlType=Text, match #26 (window "OrdersWindow") | The 26th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[25]` | `driver.FindElement(By.XPath("(//Text)[26]"))` |

**Custom(DataGridCell) "Item: Order { OrderNumber = SO-1002, Customer = Fabrikam },…"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1002": Name="Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1002" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2']"))` |
| 2 | medium | Name="Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Item: Order { OrderNumber = SO-1002, Customer = Fabrikam }, Column Display Index: 2']"))` |
| 3 | low | ControlType=Custom, match #6 (window "OrdersWindow") | The 6th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[5]` | `driver.FindElement(By.XPath("(//Custom)[6]"))` |

**Button "View"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1002": Name="View" + ControlType=Button (window "OrdersWindow") | Looks inside "SO-1002" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1002")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1002")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| 2 | low | ControlType=Button, match #15 (window "OrdersWindow") | The 15th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[14]` | `driver.FindElement(By.XPath("(//Button)[15]"))` |

**DataItem "Order { OrderNumber = SO-1003, Customer = Northwind }" #SO-1003**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SO-1003" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1003, Customer = Northwind }" + ControlType=DataItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1003, Customer = Northwind }").And(cf.ByControlType(ControlType.DataItem)))` | `driver.FindElement(By.XPath("//DataItem[@Name='Order { OrderNumber = SO-1003, Customer = Northwind }']"))` |
| 3 | low | ControlType=DataItem, match #3 (window "OrdersWindow") | The 3rd DataItem on the window. Breaks as soon as a DataItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.DataItem))[2]` | `driver.FindElement(By.XPath("(//DataItem)[3]"))` |

**Custom(DataGridCell) "SO-1003"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1003": Name="SO-1003" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1003" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Custom[@Name='SO-1003']"))` |
| 2 | medium | Name="SO-1003" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='SO-1003']"))` |
| 3 | low | ControlType=Custom, match #7 (window "OrdersWindow") | The 7th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[6]` | `driver.FindElement(By.XPath("(//Custom)[7]"))` |

**Text "SO-1003"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1003": Name="SO-1003" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1003" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("SO-1003").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Text[@Name='SO-1003']"))` |
| 2 | low | ControlType=Text, match #28 (window "OrdersWindow") | The 28th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[27]` | `driver.FindElement(By.XPath("(//Text)[28]"))` |

**Custom(DataGridCell) "Northwind"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1003": Name="Northwind" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1003" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("Northwind").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Custom[@Name='Northwind']"))` |
| 2 | medium | Name="Northwind" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Northwind").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Northwind']"))` |
| 3 | low | ControlType=Custom, match #8 (window "OrdersWindow") | The 8th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[7]` | `driver.FindElement(By.XPath("(//Custom)[8]"))` |

**Text "Northwind"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1003": Name="Northwind" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1003" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("Northwind").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Text[@Name='Northwind']"))` |
| 2 | medium | Name="Northwind" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Northwind").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Northwind']"))` |
| 3 | low | ControlType=Text, match #29 (window "OrdersWindow") | The 29th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[28]` | `driver.FindElement(By.XPath("(//Text)[29]"))` |

**Custom(DataGridCell) "Item: Order { OrderNumber = SO-1003, Customer = Northwind }…"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1003": Name="Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1003" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2']"))` |
| 2 | medium | Name="Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Item: Order { OrderNumber = SO-1003, Customer = Northwind }, Column Display Index: 2']"))` |
| 3 | low | ControlType=Custom, match #9 (window "OrdersWindow") | The 9th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[8]` | `driver.FindElement(By.XPath("(//Custom)[9]"))` |

**Button "View"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1003": Name="View" + ControlType=Button (window "OrdersWindow") | Looks inside "SO-1003" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1003")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1003")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| 2 | low | ControlType=Button, match #16 (window "OrdersWindow") | The 16th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[15]` | `driver.FindElement(By.XPath("(//Button)[16]"))` |

**DataItem "Order { OrderNumber = SO-1004, Customer = Adventure Works }" #SO-1004**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | high | AutomationId="SO-1004" (window "OrdersWindow") | The AutomationId is unique on this window and looks meaningful. IDs don't change when the text, the language or the layout changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004"))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004"))` |
| 2 | medium | Name="Order { OrderNumber = SO-1004, Customer = Adventure Works }" + ControlType=DataItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Order { OrderNumber = SO-1004, Customer = Adventure Works }").And(cf.ByControlType(ControlType.DataItem)))` | `driver.FindElement(By.XPath("//DataItem[@Name='Order { OrderNumber = SO-1004, Customer = Adventure Works }']"))` |
| 3 | low | ControlType=DataItem, match #4 (window "OrdersWindow") | The 4th DataItem on the window. Breaks as soon as a DataItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.DataItem))[3]` | `driver.FindElement(By.XPath("(//DataItem)[4]"))` |

**Custom(DataGridCell) "SO-1004"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1004": Name="SO-1004" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1004" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Custom[@Name='SO-1004']"))` |
| 2 | medium | Name="SO-1004" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='SO-1004']"))` |
| 3 | low | ControlType=Custom, match #10 (window "OrdersWindow") | The 10th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[9]` | `driver.FindElement(By.XPath("(//Custom)[10]"))` |

**Text "SO-1004"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1004": Name="SO-1004" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1004" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("SO-1004").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Text[@Name='SO-1004']"))` |
| 2 | low | ControlType=Text, match #31 (window "OrdersWindow") | The 31st Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[30]` | `driver.FindElement(By.XPath("(//Text)[31]"))` |

**Custom(DataGridCell) "Adventure Works"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1004": Name="Adventure Works" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1004" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("Adventure Works").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Custom[@Name='Adventure Works']"))` |
| 2 | medium | Name="Adventure Works" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Adventure Works").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Adventure Works']"))` |
| 3 | low | ControlType=Custom, match #11 (window "OrdersWindow") | The 11th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[10]` | `driver.FindElement(By.XPath("(//Custom)[11]"))` |

**Text "Adventure Works"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1004": Name="Adventure Works" + ControlType=Text (window "OrdersWindow") | Looks inside "SO-1004" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("Adventure Works").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Text[@Name='Adventure Works']"))` |
| 2 | medium | Name="Adventure Works" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Adventure Works").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Adventure Works']"))` |
| 3 | low | ControlType=Text, match #32 (window "OrdersWindow") | The 32nd Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[31]` | `driver.FindElement(By.XPath("(//Text)[32]"))` |

**Custom(DataGridCell) "Item: Order { OrderNumber = SO-1004, Customer = Adventure W…"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1004": Name="Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | Looks inside "SO-1004" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Custom[@Name='Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2']"))` |
| 2 | medium | Name="Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2" + ControlType=Custom (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2").And(cf.ByControlType(ControlType.Custom)))` | `driver.FindElement(By.XPath("//Custom[@Name='Item: Order { OrderNumber = SO-1004, Customer = Adventure Works }, Column Display Index: 2']"))` |
| 3 | low | ControlType=Custom, match #12 (window "OrdersWindow") | The 12th Custom on the window. Breaks as soon as a Custom is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Custom))[11]` | `driver.FindElement(By.XPath("(//Custom)[12]"))` |

**Button "View"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "SO-1004": Name="View" + ControlType=Button (window "OrdersWindow") | Looks inside "SO-1004" (DataItem) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("SO-1004")).FindFirstDescendant(cf => cf.ByName("View").And(cf.ByControlType(ControlType.Button)))` | `driver.FindElement(MobileBy.AccessibilityId("SO-1004")).FindElement(By.XPath(".//Button[@Name='View']"))` |
| 2 | low | ControlType=Button, match #17 (window "OrdersWindow") | The 17th Button on the window. Breaks as soon as a Button is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button))[16]` | `driver.FindElement(By.XPath("(//Button)[17]"))` |

**TabItem "Details"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrderTabs": Name="Details" + ControlType=TabItem (window "OrdersWindow") | Looks inside "OrderTabs" (Tab) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrderTabs")).FindFirstDescendant(cf => cf.ByName("Details").And(cf.ByControlType(ControlType.TabItem)))` | `driver.FindElement(MobileBy.AccessibilityId("OrderTabs")).FindElement(By.XPath(".//TabItem[@Name='Details']"))` |
| 2 | medium | Name="Details" + ControlType=TabItem (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Details").And(cf.ByControlType(ControlType.TabItem)))` | `driver.FindElement(By.XPath("//TabItem[@Name='Details']"))` |
| 3 | low | ControlType=TabItem, match #2 (window "OrdersWindow") | The 2nd TabItem on the window. Breaks as soon as a TabItem is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.TabItem))[1]` | `driver.FindElement(By.XPath("(//TabItem)[2]"))` |

**Text "Details"**

| Rank | Strength | Locator | Why | FlaUI | Appium |
|---|---|---|---|---|---|
| 1 | medium | inside "OrderTabs": Name="Details" + ControlType=Text (window "OrdersWindow") | Looks inside "OrderTabs" (Tab) first, where this element's name is unique. The name is shown text, so it changes if the wording or language changes. | `window.FindFirstDescendant(cf => cf.ByAutomationId("OrderTabs")).FindFirstDescendant(cf => cf.ByName("Details").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(MobileBy.AccessibilityId("OrderTabs")).FindElement(By.XPath(".//Text[@Name='Details']"))` |
| 2 | medium | Name="Details" + ControlType=Text (window "OrdersWindow") | The name is the text the user sees, so this breaks if the wording changes or the app is translated. | `window.FindFirstDescendant(cf => cf.ByName("Details").And(cf.ByControlType(ControlType.Text)))` | `driver.FindElement(By.XPath("//Text[@Name='Details']"))` |
| 3 | low | ControlType=Text, match #34 (window "OrdersWindow") | The 34th Text on the window. Breaks as soon as a Text is added, removed or moved. Use only as a last resort. | `window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text))[33]` | `driver.FindElement(By.XPath("(//Text)[34]"))` |


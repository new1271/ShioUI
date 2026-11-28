# ![ShioUI Icon](concrete-icon-small.png) ShioUI

[English Version](README.md)

**一個輕量化、以程式碼為核心、執行緒無關的 Windows 專用 UI 框架**

ShioUI 是一個使用 C# 撰寫的 UI 框架，目的是讓 UI 開發更貼近於一般程式設計。<br/>
不同於其他傳統型的 UI 框架，ShioUI 的 UI 元件並不需要通過特定的 UI 執行緒來存取，只需像普通的物件那樣對待即可

## 特點

- **執行緒無關** — 元件與視窗都能從**任何執行緒**上進行修改
- **獨立渲染執行緒** — 每個視窗都有自己的 Direct2D 渲染執行緒，以此來承擔原本屬於 UI 執行緒的渲染工作，並減少"一核有難，多核圍觀"的現象
- **拉取式的元件列舉** — `CoreWindow` 視窗類別本身不存在一個固定的元件列表，而是由子類別在 `EnumerateActiveElements()` 方法內主動列舉
- **以程式碼為核心** — 通過與常規開發無差別的 C# 程式碼，來構建應用程式的 UI
- **可組合的排版系統** — 使用可組合的 `LayoutNode` 物件所構建的表達式來直觀地描述你所想要的布局
- **自定義元件** — 通過繼承 `UIElement` 類別並根據需要來實作各種特性介面，輕鬆建立屬於自己的元件

## 執行緒模型的差異點

在傳統的 UI 框架當中，應用程式通常需要自主判斷是否需要因為更新 UI 本身而主動切換執行緒，這顯著地提高了認知成本。<br/>
ShioUI 內，這種 UI 操作能夠以最簡單的方式來達成:
```csharp
Task.Run(() =>
{
    textBox.Text = "從背景執行緒更新 UI!";
});
```

(部分 Windows 原生 API 仍具有執行緒親和性（Thread Affinity）。遇到這類操作時，請使用 `WindowMessageLoop.Invoke` 與類似的方法來封送相關操作)

## 需求

- Windows 8 或更新版本
- .NET Framework 4.7.2+
- .NET 8.0+

## 範例

目前僅有 `ShioUI.Test` 附屬專案可做為開發時的參考，更精簡的範例專案尚未開發

## 專案狀態

ShioUI 是我獨立開發的 UI 框架，API 與特性可能會隨著專案開發而產生些微變動<br/>
歡迎任何人進行反饋。不過目前此項目為興趣項目，不排除未來停止維護與開發的可能性

## 授權條款

[MIT License](LICENSE)

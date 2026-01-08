# 管件计算系统 (PipeCalculation Solutions)

基于 .NET 8.0 和 WPF 开发的法兰查询与管件计算桌面应用程序。

## 项目结构

```
PipeCalcul/
├── Models/                    # 数据模型
│   ├── Flange.cs            # 法兰模型
│   ├── PipeFitting.cs       # 管件模型
│   ├── CalculationResult.cs # 计算结果模型
│   ├── ElbowCalculationInput.cs  # 弯头计算输入
│   └── ElbowCalculationResult.cs # 弯头计算结果
├── ViewModels/               # MVVM ViewModel
│   ├── MainViewModel.cs     # 主窗口ViewModel
│   ├── FlangeQueryViewModel.cs  # 法兰查询ViewModel
│   ├── PipeCalculationViewModel.cs # 管件计算ViewModel
│   └── FlangeDetailViewModel.cs   # 法兰详情ViewModel
├── Views/                    # UI视图
│   ├── FlangeQueryView.xaml     # 法兰查询视图
│   ├── PipeCalculationView.xaml # 管件计算视图
│   └── FlangeDetailWindow.xaml  # 法兰详情窗口
├── Services/                 # 业务逻辑层
│   ├── IFlangeService.cs        # 法兰服务接口
│   ├── FlangeService.cs         # 法兰服务实现
│   ├── IPipeCalculationService.cs # 计算服务接口
│   ├── PipeCalculationService.cs  # 计算服务实现
│   └── IDataService.cs          # 数据服务接口
├── Data/                     # 数据层
│   └── DatabaseContext.cs    # 数据库上下文
└── Resources/                # 资源文件
    ├── Converters/          # 值转换器
    │   └── ValueConverters.cs
    └── Styles/              # 样式文件
        └── CommonStyles.xaml
```

## 功能模块

### 1. 法兰查询
- 按标准号、压力等级、公称直径、法兰类型进行查询
- 支持多条件组合查询
- 展示法兰详细参数和计算信息（重量、表面积）
- SQLite数据库存储法兰数据

### 2. 管件计算
- 弯头计算：展开长度、重量、下料尺寸等
- 三通计算：支管开孔、补强面积计算
- 大小头计算：锥度、展开角度计算
- 单位换算：长度和压力单位转换

## 技术栈

- **框架**: .NET 8.0 + WPF
- **架构模式**: MVVM (CommunityToolkit.Mvvm)
- **数据库**: SQLite
- **ORM**: 原生 SqliteConnection

## 依赖包

```xml
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.2" />
<PackageReference Include="Microsoft.Data.Sqlite" Version="8.0.0" />
```

## 运行项目

1. 使用 Visual Studio 2022 打开 `PipeCalculationSolutions.slnx`
2. 还原 NuGet 包
3. 按 F5 或点击"开始"按钮运行

## 后续开发计划

- [ ] 实现法兰数据的 Excel 导入导出
- [ ] 添加更多管件类型计算（四通、异径三通等）
- [ ] 实现数据备份和恢复功能
- [ ] 添加计算结果导出为 PDF
- [ ] 实现用户自定义公式功能
- [ ] 添加图表可视化功能

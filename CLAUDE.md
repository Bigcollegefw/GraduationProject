# CLAUDE.md - Geographical Adventures (毕业设计项目)

## 项目概述

这是一个基于 Unity3D 的虚拟地理环境教学游戏项目，作为毕业论文设计存在。项目使用真实的地理数据（GeoJSON矢量数据、DEM高程数据）构建一个可探索的3D地球环境，旨在提供沉浸式的地理学习体验。

**核心技术栈：**
- Unity 2020.3+ (游戏引擎)
- GeoJSON.Net (地理矢量数据解析)
- C# (.NET)
- TextMeshPro (UI文本)
- 真实地理数据：国家边界、城市位置、DEM高程数据

---

## 项目架构

```
Assets/
├── Scripts/
│   ├── Game/                      # 游戏核心逻辑
│   │   ├── Navigation/           # 导航系统（GlobeController 地球控制器）
│   │   ├── Player/               # 玩家控制（Plane 飞机）
│   │   ├── Quest/                # 任务系统（QuestSystem 任务创建与追踪）
│   │   ├── World/                # 世界加载（CountryLoader 国家数据加载）
│   │   └── UI/                   # 游戏内UI
│   ├── Generation/               # 地形生成（TerrainGenerator）
│   │   └── Terrain/             # 地形处理（HeightMapProcessor）
│   ├── Menu/                     # 菜单系统
│   ├── Localization/             # 国际化系统（支持中文）
│   └── Types/                    # 数据类型定义
├── Data/
│   └── Localization/             # 本地化资源（Chinese/ 中文翻译）
├── Graphics/
│   └── UI/Fonts/                # UI字体（阿里普惠体）
└── Plugins/3rd Party/           # 第三方插件
    └── GeoJSON.Net/             # GeoJSON解析库
```

---

## 关键系统说明

### 1. 地理数据系统
- **CountryLoader** - 加载GeoJSON格式的国家边界数据
- **CityReader** - 读取城市位置信息
- **TerrainGenerator** - 使用DEM数据生成地形高度

### 2. 任务系统 (QuestSystem)
- 基于城市的包裹递送任务
- 使用Locations.cs定义可访问的城市坐标

### 3. 导航与飞行系统
- **GlobeController** - 地球旋转与视角控制
- **Player** - 玩家飞机控制（速度、高度管理）
- **Speedometer** - 速度显示

### 4. 国际化
- **LocalizationManager** - 支持英文、中文等多语言
- **CityNameLocalizer** - 城市名称本地化

---

## 开发注意事项

### Unity开发环境
- 使用 Unity 2020.3 LTS 或更高版本
- 安装 TextMeshPro 插件
- 项目使用 .NET 4.x

### 代码规范
- 命名使用 PascalCase（公共成员）和 camelCase（私有成员）
- UI相关脚本放在 `Menu/` 或 `Game/UI/` 目录下
- 游戏逻辑与UI分离

### 数据文件
- GeoJSON 地理数据文件位于项目预设位置
- 中文本地化文件放在 `Assets/Data/Localization/Chinese/`

---

## 地理数据来源（权威开源数据）

本项目使用的地理数据均来源于国际权威开源数据库，具有高可信度和学术认可度：

### 1. 国家边界矢量数据
- **来源**：Natural Earth Data（美国国家地理空间情报局NGA支持）
- **网址**：https://www.naturalearthdata.com/
- **许可**：Public Domain（可自由使用于学术研究）
- **文件位置**：`Assets/Data/Countries/Source/Countries (low res).txt`

### 2. 城市位置数据
- **来源**：GeoNames 地理数据库 + Natural Earth
- **网址**：https://www.geonames.org/
- **说明**：包含城市坐标、人口等属性信息
- **文件位置**：`Assets/Data/Countries/Source/City Data.txt`

### 3. 首都属性数据
- **来源**：GitHub mledoze/countries
- **网址**：https://github.com/mledoze/countries
- **文件位置**：`Assets/Data/Countries/Capitals.json`

### 4. 湖泊数据
- **来源**：Natural Earth 1:10m Lakes
- **文件位置**：`Assets/Data/Countries/Source/ne_10m_lakes.txt`

### 5. 海岸线数据
- **来源**：Natural Earth 1:50m Coastline
- **文件位置**：`Assets/Data/Countries/Source/ne_50m_coastline.txt`

### 6. 城市灯光纹理
- **来源**：NASA Earth Observatory
- **网址**：https://earthobservatory.nasa.gov/features/NightLights
- **文件位置**：`Assets/Data/City Lights/Light map.png`

### 7. 地形高程/纹理
- **来源**：NASA Visible Earth
- **网址**：https://visibleearth.nasa.gov/images/73934/topography
- **文件位置**：`Assets/Data/Height/Topo Custom3 16x8.png`

### 数据来源权威性说明
| 数据类型 | 权威来源 | 许可类型 |
|---------|---------|---------|
| 国家边界 | Natural Earth (NGA支持) | Public Domain |
| 地形高程纹理 | NASA | Public Domain |
| 城市位置 | GeoNames + Natural Earth | CC BY/Public Domain |
| 城市灯光 | NASA Earth Observatory | Public Domain |
| 湖泊/海岸线 | Natural Earth | Public Domain |

---

## 常见操作

### 构建项目
```
Unity Editor: File > Build Settings > Build
```

### 运行游戏
```
在Unity Editor中点击Play按钮
```

### 修改地图数据
- 国家边界：使用GeoJSON格式
- 城市数据：在 Quest/Locations.cs 中定义城市坐标
- 地形高度：使用DEM数据

---

## 论文相关说明

这是**毕业论文设计**项目，重点展示：
1. Unity3D在虚拟地理环境构建中的应用
2. 真实地理数据（GeoJSON、DEM）的处理与渲染
3. 沉浸式地理教学体验的设计

所有修改应当注意保持代码可解释性，以便论文答辩时说明实现原理。

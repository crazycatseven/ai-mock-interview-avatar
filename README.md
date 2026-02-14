# Avatar - Unity WebGL 虚拟面试官

## 项目结构
```
Assets/
├── Scripts/
│   ├── AvatarController.cs   # 虚拟人控制（blendshape、口型、表情）
│   └── WebGLBridge.cs        # Unity ↔ React 双向通信桥
├── Plugins/
│   └── WebGL/
│       └── ReactBridge.jslib  # JS 通信插件
└── Scenes/                    # 需手动创建主场景
```

## 设置步骤

### 1. 打开项目
用 Unity 6 (6000.3.6f1) 打开此文件夹

### 2. 导入虚拟人模型
推荐来源：
- [Ready Player Me](https://readyplayer.me/) - 免费，支持 ARKit 52 blendshapes
- 下载 .glb 格式，拖入 Assets/Models/

### 3. 场景搭建
1. 创建空场景 `MainScene`
2. 导入虚拟人模型到场景
3. 创建空 GameObject 命名 `WebGLBridge`，挂载 `WebGLBridge.cs`
4. 在虚拟人上挂载 `AvatarController.cs`
5. 将 AvatarController 的 `faceMesh` 指向模型的 SkinnedMeshRenderer
6. 将 WebGLBridge 的 `avatarController` 指向 AvatarController

### 4. WebGL Build 设置
- File → Build Settings → WebGL
- Player Settings:
  - Compression Format: Disabled（开发阶段）
  - Template: Minimal
  - Code Optimization: 选 Size
- Build 输出到 `../frontend/public/unity/`

### 5. React 端集成
前端已有 `UnityAvatar.tsx` 组件，直接使用：
```tsx
import { UnityAvatar, avatarStartSpeaking, avatarStopSpeaking } from '../features/avatar/UnityAvatar';

<UnityAvatar onReady={() => console.log('Avatar ready!')} />
```

## 通信协议

### React → Unity
```js
avatarStartSpeaking()              // 开始口型动画
avatarStopSpeaking()               // 停止口型动画
avatarSetExpression('smile')       // 设置表情: smile / neutral / thinking
avatarSetBlendshapes({jawOpen: 50}) // 直接控制 blendshape
```

### Unity → React
通过 `window.dispatchEvent(new CustomEvent('unityEvent', ...))` 发送
- `unityReady` - Unity 加载完毕

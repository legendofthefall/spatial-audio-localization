# Spatial Audio Localization with 3D Camera Data  
*Enhancing spatial awareness through LiDAR-based localization and binaural rendering*

## 📌 Overview
This project explores how **LiDAR depth sensing** and **binaural rendering** can be combined to enhance **spatial awareness in AR environments**.  
We developed an **iOS-based AR prototype** in Unity that tracks sounding objects and dynamically renders their audio in real time with distance, occlusion, and reverb adjustments.

## 🎯 Objectives
- Develop an AR system that enhances spatial awareness through **binaural audio rendering**.  
- Use **LiDAR depth sensing** for real-time object localization.  
- Implement **Steam Audio** for occlusion and room reverb effects.  
- Evaluate how spatial audio perception changes with object distance, movement, and environment.  

## 🛠️ Tech Stack
- Unity **2022.3.54f1**  
- **Steam Audio SDK** (binaural rendering, ray-traced reverb)  
- **ARKit (iOS)** with LiDAR Scene Reconstruction  
- **C#** scripting for object tracking & audio adjustments  
- **iPhone 16 Pro** with LiDAR sensor  

## 🔬 Methodology
1. **Data Capture**  
   - LiDAR sensor captures depth maps and generates **3D point clouds**.  
   - Surface normals used for occlusion detection.  

2. **Unity AR Foundation Processing**  
   - Depth maps → converted into spatial mesh.  
   - Raycasting used for object tracking.  
   - Real-time 3D map of environment constructed.  

3. **Steam Audio Integration**  
   - Binaural rendering using HRTFs.  
   - Distance-based volume/reverb adjustment.  
   - Occlusion and reflection simulation.  

## 📊 Results
- **iOS prototype** successfully developed and tested.  
- Audio dynamically adapts based on LiDAR data:  
  - Closer objects → louder, less reverb  
  - Further objects → quieter, more reverb  
  - Behind walls → muffled, reduced high frequencies  
  - Large rooms → long reverb tails  
  - Small rooms → short, intense reverb  

## 📷 Media
*(Add Unity screenshots, LiDAR depth mesh visualizations, and demo videos here)*

## 🚀 Future Work
- Explore **ultrasonic sensors** as an alternative to LiDAR.  
- Compare accuracy in **low-light conditions**.  
- Extend prototype into **VR headset environments**.  
 
## 📄 References
- [Steam Audio Documentation](https://valvesoftware.github.io/steam-audio/)  
- [Apple ARKit LiDAR Docs](https://developer.apple.com/documentation/arkit)  

---

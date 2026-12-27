\# MyRPG – Daily Development Report



\*\*Date:\*\* 27 December 2026  

\*\*Project:\*\* MyRPG – Original 3D RPG Game  

\*\*Engine:\*\* Unity 6.3 LTS  

\*\*Language:\*\* C#



\## 1. Work Completed Today



\### Task 014 – Player System Testing

Successfully tested all three core player systems.



\- \[x] WASD Player Movement

\- \[x] Mouse Camera Rotation

\- \[x] Spacebar Jumping



\*\*Result:\*\* All three systems are working correctly.



\### Task 015 – Camera Collision System



Updated the existing `CameraFollow.cs` script.



Features implemented:

\- Camera collision detection using SphereCast.

\- Camera automatically adjusts its distance when obstacles are detected.

\- Smooth camera movement.

\- Preserved mouse-controlled camera rotation.

\- Preserved third-person camera follow functionality.



\*\*Issue Fixed:\*\* Corrected the camera direction calculation.



Updated code:

```csharp

Vector3 direction = rotation \* Vector3.back;

```



\*\*Result:\*\* Script compilation issue resolved and camera working correctly.



\## 2. Files Updated



| File | Work |

|---|---|

| CameraFollow.cs | Camera collision system added |

| MainWorld | Existing development scene |



\## 3. Development Progress



\- \[x] Unity project setup

\- \[x] MainWorld scene created

\- \[x] Player movement

\- \[x] Camera rotation

\- \[x] Jumping system

\- \[x] Camera collision implementation



\## 4. Next Development Tasks



1\. Task 016 – Player Animations

2\. Task 017 – Environment Design

3\. Task 018 – Village Creation

4\. Task 019 – Forest Environment



\## 5. Current Project Status



\*\*Phase 1 – Basic Player and World Setup\*\*



The player movement, camera rotation, jumping and camera collision systems have been implemented.



\*\*Development Status:\*\* Early Development – In Progress.



\---



\*MyRPG – Building an original 3D RPG adventure, one task at a time.\*


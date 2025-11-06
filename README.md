# Anavi - Gestión de Eventos

[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-blue)](https://www.microsoft.com/en-us/sql-server)  
[![C#](https://img.shields.io/badge/Backend-C%23-green)](https://docs.microsoft.com/en-us/dotnet/csharp/)  
[![ASP.NET](https://img.shields.io/badge/Framework-ASP.NET-blueviolet)](https://dotnet.microsoft.com/apps/aspnet)  
[![Bootstrap](https://img.shields.io/badge/Frontend-Bootstrap-purple)](https://getbootstrap.com/)  
[![Estado](https://img.shields.io/badge/Estado-Funcional-orange)](#estado-y-limitaciones)

**Video de introducción:** [Ver presentación](https://youtu.be/0AEZwfz_MMk)

---

## 🌟 Descripción General
Anavi Eventos es una plataforma web para la gestión de **eventos empresariales**, conectando clientes y proveedores para contratar, administrar y calificar servicios como catering, salones, sonido y entretenimiento.

> ⚠️ **Nota:** Proyecto funcional, pero **no sigue principios de código limpio** ni refactorización profesional.  

---

## 🏗 Tecnologías
- **Backend:** C# / ASP.NET  
- **Frontend:** Bootstrap (responsive)  
- **Base de datos:** SQL Server (21 tablas normalizadas, >60 procedimientos almacenados)  
- **Patrones de diseño:** Composite, Observer  
- **Otras características:** Multi-idioma, integración con APIs externas, cálculos inteligentes de recomendación  

---

## 🏛 Arquitectura
- Arquitectura de **cinco capas** con ~80 componentes modulares  
- Separación clara de responsabilidades para **escalabilidad y mantenibilidad**  

---

## ⚙ Funcionalidades Clave

### 1️⃣ Gestión de Eventos
- Definición de criterios: fecha, asistentes, presupuesto, distancia y servicios requeridos  
- Listado dinámico de proveedores con imágenes, puntuación, descripción y precios sugeridos  
- Confirmación de servicios, generación de eventos y contratos automáticos  

### 2️⃣ Cálculo Dinámico del Presupuesto
- Montos mínimo y máximo ajustables en tiempo real según el presupuesto disponible  
- Ponderación basada en histórico de eventos previos  
- Reajuste automático al seleccionar proveedores  

### 3️⃣ Recomendaciones Inteligentes
- Sugerencia automática de proveedores según disponibilidad, capacidad, presupuesto y ubicación  
- Integración con APIs externas y geolocalización (Google Maps)  

### 4️⃣ Sistema de Calificaciones y Reputación
- Clientes califican cada servicio y organizador (0-5 estrellas + reseña)  
- Promedio y desglose por nivel de estrellas  
- Filtrado por reseñas positivas/negativas  

### 5️⃣ Seguridad y Auditoría
- Autenticación segura y encriptación de contraseñas  
- Bloqueo tras intentos fallidos  
- Bitácora con login/logout, cambios críticos, backups y restores  

### 6️⃣ Permisos y Perfiles (Composite)
- Permisos individuales o heredados por perfiles  
- Control jerárquico y recursivo para evitar bucles  
- Vista personalizada según tipo de usuario: cliente, proveedor u organizador  

### 7️⃣ Multi-idioma (Observer)
- Idioma configurable dinámicamente en toda la interfaz  
- Actualización automática de textos y leyendas mediante patrón Observer  

### 8️⃣ Reportes
- Visualización interactiva de eventos y proveedores por rango de fechas  
- Exportación a formatos estándar  

---

## 🗄 Base de Datos
- SQL Server con 21 tablas normalizadas  
- Validadores de integridad y módulo Backup/Restore  

---

## 🖥 Interfaz
- Moderno, ordenado y completamente **responsive**  
- Compatible con móviles, tablets y desktop  

---

## 🎥 Videos de Demostración
- [Introducción a Anavi](https://youtu.be/0AEZwfz_MMk)  
- [Gestión de Eventos](https://youtu.be/BDYn7ldwxpM)  
- [Cálculo Dinámico del Presupuesto y Recomendaciones](https://youtu.be/zCutKMYx32g)  
- [Sistema de Calificaciones y Reputación](https://youtu.be/StipNK77aQE)  
- [Permisos y Perfiles + Patrón Composite](https://youtu.be/JOx6IyrJBGE)  

---

## 📂 Estructura del Proyecto

# React Styling Convention

## Phương pháp 1: CSS Modules (Mặc định)

```tsx
// UserCard.module.css
.card {
  border: 1px solid var(--border-color);
  border-radius: 8px;
  padding: 16px;
  background: var(--card-bg);
}

.card:hover {
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.header {
  display: flex;
  align-items: center;
  gap: 12px;
}

.avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
}
```

```tsx
// UserCard.tsx
import styles from './UserCard.module.css';

export const UserCard: FC<Props> = ({ name, avatar }) => (
  <div className={styles.card}>
    <div className={styles.header}>
      <img className={styles.avatar} src={avatar} alt={name} />
      <h3>{name}</h3>
    </div>
  </div>
);
```

## Phương pháp 2: Tailwind CSS

```tsx
// UserCard.tsx (Tailwind)
export const UserCard: FC<Props> = ({ name, avatar }) => (
  <div className="border border-gray-200 rounded-lg p-4 bg-white hover:shadow-md transition-shadow">
    <div className="flex items-center gap-3">
      <img className="w-10 h-10 rounded-full" src={avatar} alt={name} />
      <h3 className="text-lg font-semibold text-gray-900">{name}</h3>
    </div>
  </div>
);
```

## CSS Variables (Theming)

```css
/* styles/variables.css */
:root {
  /* Colors */
  --primary: #3b82f6;
  --primary-hover: #2563eb;
  --danger: #ef4444;
  --success: #22c55e;
  --warning: #f59e0b;

  /* Text */
  --text-primary: #1f2937;
  --text-secondary: #6b7280;
  --text-muted: #9ca3af;

  /* Background */
  --bg-primary: #ffffff;
  --bg-secondary: #f9fafb;
  --bg-tertiary: #f3f4f6;

  /* Border */
  --border-color: #e5e7eb;
  --border-radius: 8px;

  /* Spacing */
  --spacing-xs: 4px;
  --spacing-sm: 8px;
  --spacing-md: 16px;
  --spacing-lg: 24px;
  --spacing-xl: 32px;
}

[data-theme='dark'] {
  --text-primary: #f9fafb;
  --text-secondary: #d1d5db;
  --bg-primary: #111827;
  --bg-secondary: #1f2937;
  --border-color: #374151;
}
```

## Global Styles

```css
/* styles/global.css */
@import './variables.css';

*,
*::before,
*::after {
  box-sizing: border-box;
  margin: 0;
  padding: 0;
}

body {
  font-family: 'Inter', system-ui, -apple-system, sans-serif;
  color: var(--text-primary);
  background: var(--bg-primary);
  line-height: 1.6;
}

/* Utility classes */
.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 var(--spacing-md);
}

.spinner {
  display: flex;
  justify-content: center;
  align-items: center;
  padding: var(--spacing-xl);
}

.error {
  color: var(--danger);
  font-size: 0.875rem;
  margin-top: var(--spacing-xs);
}
```

## Quy tắc Styling

1. **CSS Modules** cho component-scoped styles (file `.module.css`)
2. **Tailwind CSS** là alternative, chọn 1 trong 2 (không mix)
3. **CSS Variables** cho theming và dark mode
4. **Không dùng inline styles** trừ dynamic values (ví dụ: width từ props)
5. **Mobile-first** responsive design
6. **BEM naming** nếu dùng CSS Modules: `.card`, `.card__header`, `.card--active`
7. **Tách global styles** vào `styles/` folder
8. **Component styles** đặt cạnh component file

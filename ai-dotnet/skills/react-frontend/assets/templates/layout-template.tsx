// ============================================================
// Layout Template cho React (TypeScript)
// Pattern: Layout component với React Router <Outlet />
// ============================================================

import { type FC, useState } from 'react';
import { Outlet, NavLink, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import styles from './MainLayout.module.css';

// =============================================
// Layout Component
// =============================================

export const MainLayout: FC = () => {
  const [sidebarOpen, setSidebarOpen] = useState(true);
  const { user, logout } = useAuthStore();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login', { replace: true });
  };

  const toggleSidebar = () => {
    setSidebarOpen((prev) => !prev);
  };

  return (
    <div className={styles.page}>
      {/* =============================================
          Sidebar Navigation
          ============================================= */}
      <aside className={`${styles.sidebar} ${sidebarOpen ? styles.expanded : styles.collapsed}`}>
        <div className={styles.sidebarHeader}>
          <a href="/" className={styles.brand}>
            <span className={styles.brandIcon}>🚀</span>
            {sidebarOpen && <span className={styles.brandText}>{{ProjectName}}</span>}
          </a>
          <button className={styles.toggleBtn} onClick={toggleSidebar}>
            {sidebarOpen ? '◀' : '▶'}
          </button>
        </div>

        <nav className={styles.nav}>
          <NavLink
            to="/"
            className={({ isActive }) =>
              `${styles.navLink} ${isActive ? styles.active : ''}`
            }
          >
            🏠 {sidebarOpen && 'Trang chủ'}
          </NavLink>

          {/* TODO: Thêm các NavLink cho từng domain */}
          <NavLink
            to="/users"
            className={({ isActive }) =>
              `${styles.navLink} ${isActive ? styles.active : ''}`
            }
          >
            👥 {sidebarOpen && 'Người dùng'}
          </NavLink>
        </nav>

        <div className={styles.sidebarFooter}>
          {user && (
            <div className={styles.userInfo}>
              {sidebarOpen && <span className={styles.userName}>{user.name}</span>}
              <button className={styles.logoutBtn} onClick={handleLogout}>
                {sidebarOpen ? 'Đăng xuất' : '🚪'}
              </button>
            </div>
          )}
        </div>
      </aside>

      {/* =============================================
          Main Content
          ============================================= */}
      <main className={styles.mainContent}>
        <header className={styles.topBar}>
          <div className={styles.breadcrumb}>
            {/* TODO: Thêm Breadcrumb component */}
          </div>
          <div className={styles.topBarActions}>
            {/* TODO: Thêm notifications, user menu */}
          </div>
        </header>

        <article className={styles.content}>
          <Outlet />
        </article>

        <footer className={styles.footer}>
          <small>
            © {new Date().getFullYear()} {{ProjectName}}. Xây dựng với .NET &amp; React.
          </small>
        </footer>
      </main>
    </div>
  );
};

// ============================================================
// Component Template cho React (TypeScript)
// Pattern: Functional Component + Props Interface
// ============================================================

import React, { type FC } from 'react';
import styles from './{{EntityName}}Card.module.css';

// =============================================
// Types
// =============================================

interface {{EntityName}}CardProps {
  item: {{EntityName}}Response;
  onEdit?: (id: string) => void;
  onDelete?: (id: string) => void;
  children?: React.ReactNode;
}

// =============================================
// Component
// =============================================

export const {{EntityName}}Card: FC<{{EntityName}}CardProps> = ({
  item,
  onEdit,
  onDelete,
  children,
}) => {
  return (
    <div className={styles.card}>
      <div className={styles.header}>
        <h3 className={styles.title}>{item.name}</h3>
        <span className={`${styles.badge} ${item.isActive ? styles.active : styles.inactive}`}>
          {item.isActive ? 'Hoạt động' : 'Ngừng'}
        </span>
      </div>

      <div className={styles.body}>
        {item.description && <p className={styles.description}>{item.description}</p>}
        {children}
      </div>

      <div className={styles.footer}>
        <span className={styles.date}>
          {new Date(item.createdAt).toLocaleDateString('vi-VN')}
        </span>
        <div className={styles.actions}>
          {onEdit && (
            <button
              className={styles.btnEdit}
              onClick={() => onEdit(item.id)}
            >
              Chỉnh sửa
            </button>
          )}
          {onDelete && (
            <button
              className={styles.btnDelete}
              onClick={() => onDelete(item.id)}
            >
              Xóa
            </button>
          )}
        </div>
      </div>
    </div>
  );
};

// ============================================================
// Zustand Store Template cho React (TypeScript)
// Pattern: Store với devtools middleware
// ============================================================

import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import type { {{EntityName}}Response } from '../types/{{entity-name}}';

// =============================================
// State Interface
// =============================================

interface {{EntityName}}State {
  // Data
  items: {{EntityName}}Response[];
  selectedItem: {{EntityName}}Response | null;

  // UI State
  isLoading: boolean;
  error: string | null;
  searchTerm: string;

  // Actions
  setItems: (items: {{EntityName}}Response[]) => void;
  setSelectedItem: (item: {{EntityName}}Response | null) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  setSearchTerm: (term: string) => void;
  addItem: (item: {{EntityName}}Response) => void;
  updateItem: (id: string, updates: Partial<{{EntityName}}Response>) => void;
  removeItem: (id: string) => void;
  reset: () => void;
}

// =============================================
// Initial State
// =============================================

const initialState = {
  items: [] as {{EntityName}}Response[],
  selectedItem: null as {{EntityName}}Response | null,
  isLoading: false,
  error: null as string | null,
  searchTerm: '',
};

// =============================================
// Store
// =============================================

export const use{{EntityName}}Store = create<{{EntityName}}State>()(
  devtools(
    (set) => ({
      ...initialState,

      setItems: (items) =>
        set({ items }, false, 'setItems'),

      setSelectedItem: (item) =>
        set({ selectedItem: item }, false, 'setSelectedItem'),

      setLoading: (isLoading) =>
        set({ isLoading }, false, 'setLoading'),

      setError: (error) =>
        set({ error }, false, 'setError'),

      setSearchTerm: (searchTerm) =>
        set({ searchTerm }, false, 'setSearchTerm'),

      addItem: (item) =>
        set(
          (state) => ({ items: [item, ...state.items] }),
          false,
          'addItem'
        ),

      updateItem: (id, updates) =>
        set(
          (state) => ({
            items: state.items.map((item) =>
              item.id === id ? { ...item, ...updates } : item
            ),
            selectedItem:
              state.selectedItem?.id === id
                ? { ...state.selectedItem, ...updates }
                : state.selectedItem,
          }),
          false,
          'updateItem'
        ),

      removeItem: (id) =>
        set(
          (state) => ({
            items: state.items.filter((item) => item.id !== id),
            selectedItem:
              state.selectedItem?.id === id ? null : state.selectedItem,
          }),
          false,
          'removeItem'
        ),

      reset: () =>
        set(initialState, false, 'reset'),
    }),
    { name: '{{EntityName}}Store' }
  )
);

// =============================================
// Selectors (optional, cho computed values)
// =============================================

export const use{{EntityName}}Count = () =>
  use{{EntityName}}Store((state) => state.items.length);

export const useFiltered{{EntityName}}s = () =>
  use{{EntityName}}Store((state) => {
    const term = state.searchTerm.toLowerCase();
    if (!term) return state.items;
    return state.items.filter(
      (item) =>
        item.name.toLowerCase().includes(term) ||
        item.description?.toLowerCase().includes(term)
    );
  });

export function deepClone<T>(obj: T): T {
  if (obj === null  || obj === undefined || typeof obj !== 'object') return obj;

  if (Array.isArray(obj)) {
    return obj.map(item => deepClone(item)) as unknown as T;
  }

  const cloned: any = {};
  for (const key in obj) {
    cloned[key] = deepClone((obj as any)[key]);
  }

  return cloned;
}

export function deleteProperty<T>(obj: T, property: string): T {
  if (obj === null || obj === undefined || typeof obj !== 'object') return undefined as T;

  const cloned = deepClone(obj);
  if (property in cloned) {
    delete (cloned as any)[property];
  }

  if (Object.keys(cloned).length === 0) {
    return undefined as T; // Return undefined if the object is empty
  }

  return cloned;
}
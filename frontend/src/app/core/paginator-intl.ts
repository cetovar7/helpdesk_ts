import { MatPaginatorIntl } from '@angular/material/paginator';

// Textos del paginador de Material en español
export function paginatorIntl(): MatPaginatorIntl {
  const intl = new MatPaginatorIntl();

  intl.nextPageLabel = 'Página siguiente';
  intl.previousPageLabel = 'Página anterior';
  intl.firstPageLabel = 'Primera página';
  intl.lastPageLabel = 'Última página';

  intl.getRangeLabel = (page: number, pageSize: number, length: number) => {
    if (length === 0) {
      return '0 de 0';
    }
    const start = page * pageSize + 1;
    const end = Math.min(start + pageSize - 1, length);
    return `${start.toLocaleString('es-CL')} – ${end.toLocaleString('es-CL')} de ${length.toLocaleString('es-CL')}`;
  };

  return intl;
}

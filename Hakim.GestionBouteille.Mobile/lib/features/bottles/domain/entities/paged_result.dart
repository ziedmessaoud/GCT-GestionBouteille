class PagedResult<T> {
  final List<T> items;
  final int     page;
  final int     pageSize;
  final int     totalCount;

  const PagedResult({
    required this.items,
    required this.page,
    required this.pageSize,
    required this.totalCount,
  });

  int  get totalPages  => (totalCount / pageSize).ceil();
  bool get hasNextPage => page < totalPages - 1;
}

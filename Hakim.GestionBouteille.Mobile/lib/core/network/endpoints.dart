class Endpoints {
  Endpoints._();

  // localhost    → Chrome / Windows desktop / iOS simulator
  // 10.0.2.2    → Android emulator
  // 192.168.x.x → Physical device on same WiFi
  static const String baseUrl = 'http://localhost:59106';

  // Auth
  static const String login   = '/api/auth/login';
  static const String refresh = '/api/auth/refresh';
  static const String logout  = '/api/auth/logout';
  static const String me      = '/api/auth/me';

  // Dashboard
  static const String dashboardSummary = '/api/dashboard/summary';

  // Bottles
  static const String bottles        = '/api/bottles';
  static String bottleDetail(dynamic uid) => '/api/bottles/$uid';
  static String bottleHistory(dynamic uid) => '/api/bottles/$uid/history';

  // Events
  static const String events = '/api/events';

  // Statistics
  static const String statsSummary     = '/api/statistics/summary';
  static const String statsByOperation = '/api/statistics/by-operation';
  static const String statsByPeriod    = '/api/statistics/by-period';

  // Reports & Terminals
  static const String reportsBottles = '/api/reports/bottles';
  static const String terminals      = '/api/terminals';
}

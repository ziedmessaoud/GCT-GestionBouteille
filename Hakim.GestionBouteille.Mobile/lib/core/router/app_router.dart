import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../features/auth/presentation/pages/login_page.dart';
import '../../features/auth/presentation/pages/profile_page.dart';
import '../../features/auth/presentation/providers/auth_provider.dart';
import '../../features/bottles/domain/entities/bottle.dart';
import '../../features/bottles/presentation/pages/bottle_detail_page.dart';
import '../../features/bottles/presentation/pages/bottles_page.dart';
import '../../features/dashboard/presentation/pages/dashboard_page.dart';
import '../../features/events/presentation/pages/events_page.dart';
import '../../features/statistics/presentation/pages/statistics_page.dart';

// ── Shell that owns the bottom nav index state ─────────────────────────────────

class _AppShell extends ConsumerStatefulWidget {
  final Widget child;
  const _AppShell({required this.child});

  @override
  ConsumerState<_AppShell> createState() => _AppShellState();
}

class _AppShellState extends ConsumerState<_AppShell> {
  int _index = 0;

  static const _routes = ['/dashboard', '/bottles', '/events', '/statistics'];

  @override
  Widget build(BuildContext context) => widget.child;

  int indexForLocation(String location) {
    for (int i = 0; i < _routes.length; i++) {
      if (location.startsWith(_routes[i])) return i;
    }
    return 0;
  }
}

// ── Router provider ────────────────────────────────────────────────────────────

final routerProvider = Provider<GoRouter>((ref) {
  return GoRouter(
    initialLocation: '/dashboard',
    redirect: (context, state) {
      final authState = ref.read(authProvider);
      final isAuth    = authState is AuthAuthenticated;
      final isLoading = authState is AuthInitial || authState is AuthLoading;
      final isLogin   = state.matchedLocation == '/login';

      if (isLoading) return null;
      if (!isAuth && !isLogin) return '/login';
      if (isAuth  && isLogin)  return '/dashboard';
      return null;
    },
    refreshListenable: GoRouterRefreshStream(ref.watch(authProvider.notifier)),
    routes: [
      // ── Auth ───────────────────────────────────────────────────────────────
      GoRoute(
        path:    '/login',
        builder: (_, __) => const LoginPage(),
      ),

      // ── Main shell ─────────────────────────────────────────────────────────
      ShellRoute(
        builder: (ctx, state, child) {
          final location = state.matchedLocation;
          int index = 0;
          if (location.startsWith('/events'))     index = 1;
          if (location.startsWith('/bottles'))    index = 2;
          if (location.startsWith('/statistics')) index = 3;

          // Rebuild child with correct nav callbacks
          return _ShellWrapper(navIndex: index, child: child);
        },
        routes: [
          GoRoute(
            path: '/dashboard',
            builder: (_, state) => Consumer(builder: (ctx, ref, _) {
              return DashboardPage(
                navIndex:    0,
                onNavChanged: (i) => _navigate(ctx, i),
              );
            }),
          ),
          GoRoute(
            path: '/bottles',
            builder: (_, state) => Consumer(builder: (ctx, ref, _) {
              return BottlesPage(
                navIndex:    2,
                onNavChanged: (i) => _navigate(ctx, i),
              );
            }),
            routes: [
              GoRoute(
                path:    ':uid',
                builder: (_, state) {
                  final uid    = int.tryParse(state.pathParameters['uid'] ?? '') ?? 0;
                  final cached = state.extra as Bottle?;
                  return BottleDetailPage(uid: uid, cached: cached);
                },
              ),
            ],
          ),
          GoRoute(
            path: '/events',
            builder: (_, state) => Consumer(builder: (ctx, ref, _) {
              return EventsPage(
                navIndex:    1,
                onNavChanged: (i) => _navigate(ctx, i),
              );
            }),
          ),
          GoRoute(
            path: '/statistics',
            builder: (_, state) => Consumer(builder: (ctx, ref, _) {
              return StatisticsPage(
                navIndex:    3,
                onNavChanged: (i) => _navigate(ctx, i),
              );
            }),
          ),
        ],
      ),

      // ── Profile (outside shell — no bottom nav) ────────────────────────
      GoRoute(
        path:    '/profile',
        builder: (_, __) => const ProfilePage(),
      ),
    ],
    errorBuilder: (_, state) => Scaffold(
      body: Center(child: Text('Page introuvable: ${state.error}')),
    ),
  );
});

void _navigate(BuildContext ctx, int i) {
  const routes = ['/dashboard', '/events', '/bottles', '/statistics'];
  if (i >= 0 && i < routes.length) ctx.go(routes[i]);
}

// ── Wrapper that just passes through (shell already handles nav) ───────────────

class _ShellWrapper extends StatelessWidget {
  final int    navIndex;
  final Widget child;
  const _ShellWrapper({required this.navIndex, required this.child});

  @override
  Widget build(BuildContext context) => child;
}

// ── GoRouterRefreshStream ─────────────────────────────────────────────────────

class GoRouterRefreshStream extends ChangeNotifier {
  GoRouterRefreshStream(StateNotifier<dynamic> notifier) {
    notifier.addListener((_) => notifyListeners());
  }
}

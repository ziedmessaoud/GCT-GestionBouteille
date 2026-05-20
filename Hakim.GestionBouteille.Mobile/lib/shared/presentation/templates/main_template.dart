import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../../core/constants/app_colors.dart';
import '../../../features/auth/presentation/providers/auth_provider.dart';
import '../../../presentation/widgets/organisms/bottom_nav_bar.dart';

class MainTemplate extends ConsumerWidget {
  final String            title;
  final Widget            body;
  final List<Widget>?     actions;
  final Widget?           floatingActionButton;
  final int               currentNavIndex;
  final ValueChanged<int> onNavChanged;
  final Widget?           bottomSheet;

  const MainTemplate({
    super.key,
    required this.title,
    required this.body,
    required this.currentNavIndex,
    required this.onNavChanged,
    this.actions,
    this.floatingActionButton,
    this.bottomSheet,
  });

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final c         = AppColors.of(context);
    final authState = ref.watch(authProvider);
    final user      = authState is AuthAuthenticated ? authState.user : null;
    final initials  = user != null && user.username.isNotEmpty
        ? user.username[0].toUpperCase()
        : '?';

    final profileButton = Padding(
      padding: const EdgeInsets.only(right: 8),
      child: GestureDetector(
        onTap: () => context.push('/profile'),
        child: CircleAvatar(
          radius:          17,
          backgroundColor: c.primary.withOpacity(0.15),
          child: Text(
            initials,
            style: TextStyle(
              fontSize:   13,
              fontWeight: FontWeight.w700,
              color:      c.primary,
            ),
          ),
        ),
      ),
    );

    return Scaffold(
      appBar: AppBar(
        title:   Text(title),
        actions: [...?actions, profileButton],
        bottom: PreferredSize(
          preferredSize: const Size.fromHeight(0.5),
          child: Container(height: 0.5, color: c.border),
        ),
      ),
      body: body,
      floatingActionButton: floatingActionButton,
      bottomSheet: bottomSheet,
      bottomNavigationBar: BottomNavBar(
        currentIndex: currentNavIndex,
        onTap:        onNavChanged,
      ),
    );
  }
}

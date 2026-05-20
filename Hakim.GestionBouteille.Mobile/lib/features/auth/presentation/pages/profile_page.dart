import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../../../../shared/presentation/atoms/app_button.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/atoms/app_divider.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../../../core/theme/theme_provider.dart';
import '../providers/auth_provider.dart';

class ProfilePage extends ConsumerWidget {
  const ProfilePage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final c         = AppColors.of(context);
    final authState = ref.watch(authProvider);
    final themeMode = ref.watch(themeProvider);
    final user      = authState is AuthAuthenticated ? authState.user : null;

    ref.listen<AuthState>(authProvider, (_, next) {
      if (next is AuthUnauthenticated) context.go('/login');
    });

    final initials = user != null && user.username.isNotEmpty
        ? user.username[0].toUpperCase()
        : '?';

    return Scaffold(
      appBar: AppBar(
        title: const Text('Mon profil'),
        leading: IconButton(
          icon:      const Icon(Icons.arrow_back),
          onPressed: () => context.pop(),
        ),
        actions: const [],
        bottom: PreferredSize(
          preferredSize: const Size.fromHeight(0.5),
          child: Container(height: 0.5, color: c.border),
        ),
      ),
      body: ListView(
        padding: const EdgeInsets.all(AppSpacing.md),
        children: [
          // ── Avatar + name ─────────────────────────────────────────────────
          Center(
            child: Column(
              children: [
                const SizedBox(height: AppSpacing.lg),
                CircleAvatar(
                  radius:          52,
                  backgroundColor: c.primary.withOpacity(0.12),
                  child: Text(
                    initials,
                    style: TextStyle(
                      fontSize:   40,
                      fontWeight: FontWeight.w700,
                      color:      c.primary,
                    ),
                  ),
                ),
                const SizedBox(height: AppSpacing.md),
                AppText(user?.username ?? '—', variant: TextVariant.headline),
                const SizedBox(height: 4),
                Container(
                  padding: const EdgeInsets.symmetric(
                      horizontal: AppSpacing.md, vertical: 4),
                  decoration: BoxDecoration(
                    color:        c.badgeBlueBg,
                    borderRadius: BorderRadius.circular(20),
                  ),
                  child: Text(
                    user?.role ?? '—',
                    style: TextStyle(
                        fontSize: 13,
                        fontWeight: FontWeight.w600,
                        color: c.badgeBlueText),
                  ),
                ),
              ],
            ),
          ),
          const SizedBox(height: AppSpacing.xl),

          // ── Session info ──────────────────────────────────────────────────
          _Section(
            title: 'Session',
            children: [
              _InfoRow(
                icon:  Icons.badge_outlined,
                label: 'Identifiant',
                value: 'ID ${user?.userId ?? '—'}',
              ),
              if (user?.expiresAt != null)
                _InfoRow(
                  icon:  Icons.timer_outlined,
                  label: 'Expire à',
                  value: DateFormat('HH:mm dd/MM/yyyy')
                      .format(user!.expiresAt.toLocal()),
                  valueColor: user.expiresAt.isBefore(DateTime.now())
                      ? c.error
                      : c.success,
                ),
            ],
          ),
          const SizedBox(height: AppSpacing.lg),

          // ── Appearance ────────────────────────────────────────────────────
          _Section(
            title: 'Apparence',
            children: [
              _ThemeTile(current: themeMode),
            ],
          ),
          const SizedBox(height: AppSpacing.lg),

          // ── Permissions ───────────────────────────────────────────────────
          if (user != null && user.permissions.isNotEmpty) ...[
            _Section(
              title: 'Permissions (${user.permissions.length})',
              children: [
                const SizedBox(height: AppSpacing.xs),
                Wrap(
                  spacing:    AppSpacing.sm,
                  runSpacing: AppSpacing.sm,
                  children: user.permissions
                      .map((p) => _PermChip(label: p))
                      .toList(),
                ),
              ],
            ),
            const SizedBox(height: AppSpacing.xl),
          ],

          const AppDivider(),
          const SizedBox(height: AppSpacing.lg),

          // ── Logout ────────────────────────────────────────────────────────
          AppButton(
            label:       'Se déconnecter',
            variant:     AppButtonVariant.danger,
            fullWidth:   true,
            leadingIcon: Icons.logout,
            height:      50,
            onPressed:   () async {
              final confirmed = await showDialog<bool>(
                context: context,
                builder: (_) => AlertDialog(
                  title:   const Text('Déconnexion'),
                  content: const Text('Voulez-vous vous déconnecter ?'),
                  actions: [
                    TextButton(
                      onPressed: () => Navigator.pop(context, false),
                      child:     const Text('Annuler'),
                    ),
                    TextButton(
                      style: TextButton.styleFrom(
                          foregroundColor: AppColors.of(context).error),
                      onPressed: () => Navigator.pop(context, true),
                      child:     const Text('Déconnecter'),
                    ),
                  ],
                ),
              );
              if (confirmed == true) {
                await ref.read(authProvider.notifier).logout();
              }
            },
          ),
          const SizedBox(height: AppSpacing.xl),
        ],
      ),
    );
  }
}

// ── Small widgets ──────────────────────────────────────────────────────────────

class _Section extends StatelessWidget {
  final String       title;
  final List<Widget> children;
  const _Section({required this.title, required this.children});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        AppText(title,
            variant: TextVariant.label, color: c.textSecondary),
        const SizedBox(height: AppSpacing.sm),
        Container(
          decoration: BoxDecoration(
            color:        Theme.of(context).cardColor,
            borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
            border:       Border.all(color: c.border, width: 0.5),
          ),
          padding: const EdgeInsets.symmetric(
              horizontal: AppSpacing.md, vertical: AppSpacing.sm),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: children,
          ),
        ),
      ],
    );
  }
}

class _InfoRow extends StatelessWidget {
  final IconData icon;
  final String   label;
  final String   value;
  final Color?   valueColor;
  const _InfoRow({
    required this.icon,
    required this.label,
    required this.value,
    this.valueColor,
  });

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: AppSpacing.sm),
      child: Row(
        children: [
          Icon(icon, size: 18, color: c.textSecondary),
          const SizedBox(width: AppSpacing.sm),
          Expanded(child: AppText(label, variant: TextVariant.body)),
          AppText(value,
              variant: TextVariant.label,
              color: valueColor ?? c.textPrimary),
        ],
      ),
    );
  }
}

class _ThemeTile extends ConsumerWidget {
  final ThemeMode current;
  const _ThemeTile({required this.current});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final c = AppColors.of(context);

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: AppSpacing.sm),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Row label
          Row(
            children: [
              Icon(Icons.palette_outlined, size: 18, color: c.textSecondary),
              const SizedBox(width: AppSpacing.sm),
              AppText('Thème', variant: TextVariant.body),
            ],
          ),
          const SizedBox(height: AppSpacing.sm),

          // Segmented control — full width
          SizedBox(
            width: double.infinity,
            child: SegmentedButton<ThemeMode>(
              segments: [
                ButtonSegment(
                  value: ThemeMode.system,
                  icon: Icon(
                    Icons.brightness_auto,
                    size: 15,
                    color: current == ThemeMode.system
                        ? c.primary
                        : c.textSecondary,
                  ),
                  label: Text('Auto'),
                ),
                ButtonSegment(
                  value: ThemeMode.light,
                  icon: Icon(
                    Icons.light_mode_outlined,
                    size: 15,
                    color: current == ThemeMode.light
                        ? c.primary
                        : c.textSecondary,
                  ),
                  label: Text('Clair'),
                ),
                ButtonSegment(
                  value: ThemeMode.dark,
                  icon: Icon(
                    Icons.dark_mode_outlined,
                    size: 15,
                    color: current == ThemeMode.dark
                        ? c.primary
                        : c.textSecondary,
                  ),
                  label: Text('Sombre'),
                ),
              ],
              selected:         {current},
              showSelectedIcon: false,
              onSelectionChanged: (s) =>
                  ref.read(themeProvider.notifier).setMode(s.first),
              style: ButtonStyle(
                tapTargetSize: MaterialTapTargetSize.shrinkWrap,
                visualDensity: VisualDensity.compact,
                // Selected segment: primary tint bg + primary text
                backgroundColor: WidgetStateProperty.resolveWith((states) =>
                    states.contains(WidgetState.selected)
                        ? c.primary.withOpacity(0.12)
                        : Colors.transparent),
                foregroundColor: WidgetStateProperty.resolveWith((states) =>
                    states.contains(WidgetState.selected)
                        ? c.primary
                        : c.textSecondary),
                // Border uses theme outline color
                side: WidgetStateProperty.all(
                    BorderSide(color: c.border, width: 0.8)),
                textStyle: WidgetStateProperty.all(
                  const TextStyle(
                      fontSize: 11, fontWeight: FontWeight.w500),
                ),
              ),
            ),
          ),
        ],
      ),
    );
  }
}

class _PermChip extends StatelessWidget {
  final String label;
  const _PermChip({required this.label});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
      decoration: BoxDecoration(
        color:        c.badgeBlueBg,
        borderRadius: BorderRadius.circular(20),
        border:       Border.all(color: c.primary.withOpacity(0.2)),
      ),
      child: Text(
        label,
        style: TextStyle(
          fontSize:   11,
          color:      c.badgeBlueText,
          fontWeight: FontWeight.w500,
        ),
      ),
    );
  }
}

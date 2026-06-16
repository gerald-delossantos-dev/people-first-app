export interface Metric { label: string; value: string; change: string; icon: string; tone: string; }
export interface Okr { title: string; subtitle: string; progress: number; status: string; tone: string; icon: string; }
export interface FeedbackSummary { label: string; count: number; percentage: number; tone: string; }
export interface Feedback { author: string; team: string; initials: string; message: string; timeAgo: string; }
export interface Badge { name: string; icon: string; tone: string; }
export interface Recognition { employee: string; team: string; recognizedBy: string; timeAgo: string; message: string; avatar: string; }
export interface Announcement { title: string; description: string; tag: string; timeAgo: string; }
export interface EventItem { title: string; date: string; time: string; action: string; }
export interface DashboardData {
  metrics: Metric[];
  okrs: Okr[];
  feedbackScore: string;
  feedbackChange: string;
  feedbackSummary: FeedbackSummary[];
  recentFeedback: Feedback;
  badges: Badge[];
  badgesThisMonth: number;
  recognition: Recognition;
  announcement: Announcement;
  upcomingEvent: EventItem;
}

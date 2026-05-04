export interface ApiResponse<T> {
  ok: boolean;
  data: T | null;
  error: { code: string; message: string } | null;
}

export interface LoginResponse {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  token: string;
}

export interface UserProfile {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  bio: string | null;
  enabled: boolean;
}

export interface SchoolClass {
  id: number;
  teacherId: number;
  teacherName: string | null;
  name: string;
  description: string | null;
  joinCode: string;
  language: string | null;
  createdAt: string;
}

export interface ClassMember {
  id: number;
  studentId: number;
  firstName: string;
  lastName: string;
  email: string;
  joinedAt: string;
}

export interface Deck {
  id: number;
  teacherId: number;
  title: string;
  description: string | null;
  level: string;
  imageUrl: string | null;
  createdAt: string;
}

export interface DeckDetail extends Deck {
  assignedClasses: { id: number; name: string }[];
}

export interface Card {
  id: number;
  deckId: number;
  front: string;
  back: string;
  imagePath: string | null;
  createdAt: string;
}

export interface NextCardResponse {
  card: { id: number; front: string; back: string; imagePath: string | null } | null;
  progress: { status: string; correctStreak: number; wrongStreak: number } | null;
  deckTitle: string | null;
  message: string | null;
}

export interface ProgressStats {
  overall: { totalStudied: number; totalKnown: number; totalLearning: number };
  byDeck: DeckProgress[];
}

export interface DeckProgress {
  deckId: number;
  deckTitle: string;
  className: string | null;
  totalCards: number;
  knownCards: number;
  learningCards: number;
  progress: number;
}

export interface TaskItem {
  id: number;
  classId: number;
  deckId: number | null;
  deckTitle: string | null;
  title: string;
  description: string | null;
  dueDate: string | null;
  createdAt: string;
}

export interface AdminUser {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  enabled: boolean;
  bio: string | null;
}

export interface AdminClass {
  id: number;
  name: string;
  description: string | null;
  teacherId: number;
  teacherName: string | null;
  joinCode: string;
  language: string | null;
  createdAt: string;
}

exp
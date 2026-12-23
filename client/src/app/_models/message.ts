import { Member } from './member';

export interface Message {
    id: number;
    sender: string;
    /** The sentence from the recipient's profile that this message answers. */
    line: string | null;
    text: string;
    sentAt: string;
}

export interface Conversation {
    with: Member;
    latest: Message;
}
